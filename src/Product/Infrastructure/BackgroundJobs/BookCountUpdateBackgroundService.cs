using Microsoft.EntityFrameworkCore;
using Product.Infrastructure.Data;
using StackExchange.Redis;

namespace Product.Infrastructure.BackgroundJobs
{
    public class BookCountUpdateBackgroundService : BackgroundService
    {
        private const string ViewCountKey = "book:Increase-count";
        private readonly IConnectionMultiplexer _redis; 
        private readonly IServiceScopeFactory _scopeFactory;
        public BookCountUpdateBackgroundService(IConnectionMultiplexer redis, IServiceScopeFactory scopeFactory)
        {
            _redis = redis;
            _scopeFactory = scopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(20));
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await SyncViewAsync(stoppingToken);
            }
        }
        private async Task SyncViewAsync(CancellationToken cancellationToken)
        {
            var db = _redis.GetDatabase();
            if(!await db.KeyExistsAsync(ViewCountKey)) return;

            var processingViewCount = $"{ViewCountKey}:processing:{Guid.NewGuid():N}";
            try
            {
                await db.KeyRenameAsync(ViewCountKey, processingViewCount);
            }
            catch (RedisServerException)
            {
                return;
            }

            var entries = await db.HashGetAllAsync(processingViewCount);
            
            if(entries.Length == 0)
            {
                await db.KeyDeleteAsync(processingViewCount);
                return;
            }

            using var scope = _scopeFactory.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            foreach (var entry in entries)
            {
                if(Guid.TryParse(entry.Name.ToString(), out var bookId) && entry.Value.TryParse(out long delta) && delta > 0)
                {
                    await dbContext.BookMetrics
                        .Where(x => x.BookId == bookId)
                        .ExecuteUpdateAsync(s => s.SetProperty(m => m.ViewCount, m => m.ViewCount + delta), cancellationToken);
                }
            }

            await db.KeyDeleteAsync(processingViewCount);
        }
    }
}
