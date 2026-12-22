using BookStore.Common.Caching;
using BookStore.Common.Messaging.Contracts;
using BookStore.Common.Messaging.Interfaces;
using Microsoft.EntityFrameworkCore;
using Product.Application.DTOs;
using Product.Application.DTOs.Common;
using Product.Application.Interfaces;
using Product.Domain.Entity;
using Product.Domain.Interfaces;

namespace Product.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IDistributedLockService _lockService;
        private readonly ICacheService _cacheService;
        private readonly ILogger<BookService> _logger;
        private IMessagePublisher _publisher;
        public BookService(
            IBookRepository bookRepository, 
            IAuthorRepository authorRepository, 
            IGenreRepository genreRepository, 
            IDistributedLockService lockService, 
            ICacheService cacheService,
            ILogger<BookService> logger, 
            IMessagePublisher publisher)
        {
            this._bookRepository = bookRepository;
            this._authorRepository = authorRepository;
            this._genreRepository = genreRepository;
            this._lockService = lockService;
            this._cacheService = cacheService;
            this._logger = logger;
            this._publisher = publisher;
        }
        public async Task<TableResponse<BookDTO>> Get(QueryParams? queryParams)
        {
            var query = _bookRepository.GetSet().AsNoTracking();

            if (!String.IsNullOrWhiteSpace(queryParams?.Search))
            {
                query = query.Where(item => item.Title.Contains(queryParams.Search.Trim()));
            }

            query = queryParams?.OrderBy?.Trim().ToLower() switch
            {
                "title" => query.OrderBy(b => b.Title),
                "title_desc" => query.OrderByDescending(b => b.Title),
                "price" => query.OrderBy(b => b.Price),
                "price_desc" => query.OrderByDescending(b => b.Price),
                _ => query.OrderBy(b => b.Title) // Default ordering by Title
            };

            int pageSize = queryParams?.PageSize ?? 10;
            int startIndex = (queryParams?.PageNumber - 1) * pageSize ?? 0;

            var totalRecords = await query.CountAsync();

            if(totalRecords == 0)
            {
                return new TableResponse<BookDTO>(
                    [],
                    totalRecords,
                    queryParams?.PageNumber ?? 1,
                    pageSize
                );
            }

            var data = await query
                .Skip(startIndex)
                .Take(pageSize)
                .Select(book => new BookDTO
                {
                    Id = book.Id,
                    Title = book.Title,
                    Description = book.Description,
                    AuthorName = book.Author.Name,
                    Price = book.Price,
                    Inventory = book.Inventory.AvailableQuantity
                })
                .ToListAsync();

            return new TableResponse<BookDTO>(
                data,
                totalRecords,
                queryParams?.PageNumber ?? 1,
                pageSize
            );
        }
        public async Task<BookDetailDTO?> Get(Guid id)
        {
            var query = _bookRepository.GetSet(item => item.Id == id).Select(book => new BookDetailDTO {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                Price = book.Price,
                Inventory = book.Inventory.AvailableQuantity,
                ViewCount = book.Metrics.ViewCount,
                Genres = book.Genres.Select(g => new BookGenreDTO { Id = g.Id, Name = g.Name }).ToList(),
                Author =  new BookAuthorDTO { Id = book.Author.Id, Name = book.Author.Name }
            });

            return await query.FirstOrDefaultAsync();
        }
        public async Task Add(BookCreateDTO dto)
        {
            var authorExists = await _authorRepository.GetSet().AnyAsync(a => a.Id == dto.AuthorId);

            if (!authorExists)
                throw new KeyNotFoundException($"Author with ID {dto.AuthorId} not found.");

            var genreIds = dto.GenreIds.Distinct().ToList();

            var genreList = await _genreRepository.GetSet()
                .Where(g => genreIds.Contains(g.Id))
                .ToListAsync();

            if (genreList.Count != genreIds.Count)
            {
                var missingGenres = genreIds.Except(genreList.Select(g => g.Id));
                throw new KeyNotFoundException($"Genres with IDs {string.Join(", ", missingGenres)} not found.");
            }

            var author = new AuthorEntity { Id = dto.AuthorId, Name = "" };

            _authorRepository.Attach(author);

            var entity = new BookEntity
            {
                Title = dto.Title,
                Author = author,
                Description = dto.Description,
                Genres = genreList,
                Price = dto.Price,
                Inventory = new InventoryEntity
                {
                    AvailableQuantity = dto.Inventory
                },
                Metrics = new BookMetricsEntity
                {
                    ViewCount = 0
                }
            };

            await _bookRepository.AddAsync(entity);
        }
        public async Task AddStock(BookInventoryDTO dto, CancellationToken cancellationToken = default)
        {
            var key = GetKey(dto.BookId);

            int retryCount = 0;
            while (retryCount < 30)
            {
                await using var redisLock = await _lockService.AcquireLockAsync(key, TimeSpan.FromSeconds(5));

                if(redisLock != null)
                {
                    var book = await _bookRepository.GetSet()
                        .Include(b => b.Inventory).
                        Where(b => b.Id == dto.BookId)
                        .FirstOrDefaultAsync(cancellationToken) ??
                        throw new KeyNotFoundException("Book id not found");

                    book.Inventory.AvailableQuantity += dto.Amount;

                    await _bookRepository.SaveChangesAsync(cancellationToken);

                    return;
                }

                await Task.Delay(50, cancellationToken);
                retryCount++;
            }

            throw new TimeoutException("System busy, could not acquire lock.");
        }
        public async Task ReserveOrderStockAsync(ReserveStockEvent stockEvent, CancellationToken cancellationToken = default)
        {
            // Sort the items by BookId to ensure a consistent lock acquisition order
            var sortedItems = stockEvent.Items.OrderBy(item => item.BookId).ToList();
            var acquiredLocks = new List<IAsyncDisposable>();

            try
            {
                foreach(var item in sortedItems)
                {
                    var itemKey = GetKey(item.BookId);

                    var retry = 0;
                    IAsyncDisposable? redisLock = null;
                    // Retry acquiring the lock for up to 30 attempts (approximately 1.5 seconds)
                    while (retry < 30)
                    {
                        redisLock = await _lockService.AcquireLockAsync(itemKey, TimeSpan.FromSeconds(5));
                        if (redisLock != null) break;

                        await Task.Delay(50, cancellationToken);
                        retry++;
                    }

                    if (redisLock == null)
                    {
                        // If we couldn't acquire the lock after retries, throw an exception
                        throw new InvalidOperationException($"System busy, could not acquire lock for book {item.BookId}");
                    }

                    acquiredLocks.Add(redisLock);
                }

                // After acquiring all locks, proceed with the stock reservation logic
                var bookIds = sortedItems.Select(i => i.BookId).ToList();

                var books = await _bookRepository.GetSet()
                    .Include(b => b.Inventory)
                    .Where(b => bookIds.Contains(b.Id))
                    .ToListAsync(cancellationToken);

                foreach (var item in sortedItems)
                {
                    var book = books.FirstOrDefault(b => b.Id == item.BookId);
                    if (book == null)
                    {
                        throw new KeyNotFoundException($"Book with ID {item.BookId} not found.");
                    }
                    if (book.Inventory.AvailableQuantity < item.Amount)
                    {
                        throw new ArgumentException($"Invalid amount for book {item.BookId}. Available: {book.Inventory.AvailableQuantity}, Requested: {item.Amount}");
                    }
                    // Update the quantities
                    book.Inventory.AvailableQuantity -= item.Amount;
                    book.Inventory.ReservedQuantity += item.Amount;
                }
                await _bookRepository.SaveChangesAsync(cancellationToken);
                var orderPlacedEvent = new OrderReservedEvent
                {
                    OrderId = stockEvent.OrderId
                };
                // Publish the OrderReservedEvent to notify that the stock has been successfully reserved
                await _publisher.PublishAsync("order.placed", orderPlacedEvent, cancellationToken);
            }
            catch(ArgumentException exception)
            {
                // If any exception occurs during the stock reservation process, publish an OrderRejectedEvent
                var orderRejectedEvent = new OrderRejectedEvent
                {
                    OrderId = stockEvent.OrderId,
                    Reason = exception.Message
                };
                await _publisher.PublishAsync("order.rejected", orderRejectedEvent, cancellationToken);
                _logger.LogError(exception, "Error reserving stock for order {OrderId}: {Message}", stockEvent.OrderId, exception.Message);
            }
            finally
            {
                // Release all acquired locks
                var releaseTasks = acquiredLocks.Select(lockObj => lockObj.DisposeAsync().AsTask());
                await Task.WhenAll(releaseTasks);
            }
        }
        public async Task UpdateCount(Guid BookId, CancellationToken cancellationToken = default)
        {
            await _cacheService.HashIncrementAsync("book:Increase-count", BookId.ToString(), 1);
        }
        private string GetKey(Guid BookId) => $"book:{BookId}";
    }
}
