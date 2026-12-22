using BookStore.Common.Messaging.Contracts;
using Product.Application.DTOs;
using Product.Application.DTOs.Common;

namespace Product.Application.Interfaces
{
    public interface IBookService
    {
        Task<TableResponse<BookDTO>> Get(QueryParams? queryParams);
        Task<BookDetailDTO?> Get(Guid id);
        Task Add(BookCreateDTO dto);
        Task AddStock(BookInventoryDTO dto, CancellationToken cancellationToken = default);
        Task ReserveOrderStockAsync(ReserveStockEvent stockEvent, CancellationToken cancellationToken = default);
        Task UpdateCount(Guid BookId,CancellationToken cancellationToken = default);
    }
}
