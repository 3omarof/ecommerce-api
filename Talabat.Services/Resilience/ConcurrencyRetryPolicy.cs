using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
using Talabat.core.Repositories.contract;
using Talabat.core.Shared.Errors;
using Talabat.core.Shared.Results;

namespace Talabat.Services.Resilience
{
    public class ConcurrencyRetryPolicy
    {
        private readonly ILogger<ConcurrencyRetryPolicy> _logger;
        private static readonly Random _jitter = new();

        public ConcurrencyRetryPolicy(ILogger<ConcurrencyRetryPolicy> logger)
        {
            _logger = logger;
        }

        public async Task<Result<T>> ExecuteWithRetryAsync<T>(Func<Task<Result<T>>> operation)
        {
            var retryCount = 0;

            while (true)
            {
                try
                {
                    return await operation();
                }
                catch (DbUpdateConcurrencyException ex) when (retryCount < 3)
                {
                    retryCount++;
                    var jitteredDelay = TimeSpan.FromMilliseconds(200 * retryCount + _jitter.Next(0, 100));
                    _logger.LogWarning(ex,
                        "Concurrency conflict detected. Retry attempt {RetryCount} of 3 after {Delay}ms.",
                        retryCount, jitteredDelay.TotalMilliseconds);
                    await Task.Delay(jitteredDelay);
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.LogError(ex, "Concurrency conflict persisted after 3 retries. Returning failure.");
                    return Result<T>.Failure(new Error(
                        "Concurrency.Conflict",
                        "The item was updated by another request. Please refresh and try again."));
                }
            }
        }
    }
}
