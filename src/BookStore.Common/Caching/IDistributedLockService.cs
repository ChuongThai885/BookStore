using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Common.Caching
{
    public interface IDistributedLockService
    {
        Task<IAsyncDisposable?> AcquireLockAsync(string resourceKey, TimeSpan expiration);
    }
}
