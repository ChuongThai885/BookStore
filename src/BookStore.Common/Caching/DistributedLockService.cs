using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Common.Caching
{
    public class DistributedLockService: IDistributedLockService
    {
        private readonly IConnectionMultiplexer _redis;
        public DistributedLockService(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        public async Task<IAsyncDisposable?> AcquireLockAsync(string resourceKey, TimeSpan expiration)
        {
            var db = _redis.GetDatabase();

            var lockToken = Guid.NewGuid().ToString();

            bool acquired = await db.LockTakeAsync(resourceKey, lockToken, expiration);

            if(acquired)
            {
                return new RedisLock(db, resourceKey, lockToken);
            }

            return null;
        }
        public class RedisLock: IAsyncDisposable
        {
            private readonly IDatabase _db;
            private readonly string _resourceKey;
            private readonly string _lockToken;
            private bool _disposed;
            public RedisLock(IDatabase db, string resourceKey, string lockToken)
            {
                _db = db;
                _resourceKey = resourceKey;
                _lockToken = lockToken;
            }

            public async ValueTask DisposeAsync()
            {
                if (!_disposed)
                {
                    await _db.LockReleaseAsync(_resourceKey, _lockToken);
                    _disposed = true;
                }
            }
        }
    }
}
