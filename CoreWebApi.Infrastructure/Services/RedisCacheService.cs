using System.Text.Json;
using CoreWebApi.Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace CoreWebApi.Infrastructure.Services
{
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<RedisCacheService> _logger;

        public RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                var cachedData = await _cache.GetStringAsync(key);
                if (string.IsNullOrEmpty(cachedData))
                {
                    return default;
                }

                _logger.LogInformation("[Redis Cache HIT] Key: {Key}", key);
                return JsonSerializer.Deserialize<T>(cachedData);
            }
            catch (Exception ex)
            {
                // Graceful Degradation: Log Redis connection / operation error and fallback silently
                _logger.LogWarning(ex, "[Redis Cache Failure] Failed to read key '{Key}'. Gracefully falling back to Database.", key);
                return default;
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            try
            {
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
                };

                var serializedData = JsonSerializer.Serialize(value);
                await _cache.SetStringAsync(key, serializedData, options);
                _logger.LogInformation("[Redis Cache SET] Key: {Key} (TTL: {TTL} mins)", key, (expiration ?? TimeSpan.FromMinutes(10)).TotalMinutes);
            }
            catch (Exception ex)
            {
                // Graceful Degradation: Log Redis write error and proceed without breaking application
                _logger.LogWarning(ex, "[Redis Cache Failure] Failed to write key '{Key}'. Proceeding without cache.", key);
            }
        }

        public async Task RemoveAsync(string key)
        {
            try
            {
                await _cache.RemoveAsync(key);
                _logger.LogInformation("[Redis Cache REMOVE] Key: {Key}", key);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[Redis Cache Failure] Failed to remove key '{Key}'.", key);
            }
        }
    }
}
