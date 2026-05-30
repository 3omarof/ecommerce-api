using StackExchange.Redis;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Talabat.core.Entites;
using Talabat.core.Repositories.contract;

namespace Talabat.Repos
{
    public class BasketRepository : IBasketRepository
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        private readonly IConnectionMultiplexer _redis;
        private readonly IDatabase _database;
        private readonly ILogger<BasketRepository> _logger;

        public BasketRepository(IConnectionMultiplexer redis, ILogger<BasketRepository> logger)
        {
            _redis = redis;
            _database = redis.GetDatabase();
            _logger = logger;
        }

        public async Task<Basket?> GetBasketAsync(Guid basketId)
        {
            try
            {
                if (!_redis.IsConnected)
                {
                    _logger.LogWarning("Redis connection unavailable while fetching basket {BasketId}.", basketId);
                    return null;
                }

                var data = await _database.StringGetAsync(basketId.ToString());

                if (data.IsNullOrEmpty)
                    return null;

                return JsonSerializer.Deserialize<Basket>(data!, SerializerOptions);
            }
            catch (RedisException ex)
            {
                _logger.LogError(ex, "Redis error while fetching basket {BasketId}.", basketId);
                return null;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize basket {BasketId} from Redis.", basketId);
                return null;
            }
        }

        public async Task<Basket?> UpdateBasketAsync(Basket basket)
        {
            try
            {
                if (!_redis.IsConnected)
                {
                    _logger.LogWarning("Redis connection unavailable while updating basket {BasketId}.", basket.Id);
                    return null;
                }

                var serializedBasket = JsonSerializer.Serialize(basket, SerializerOptions);
                var created = await _database.StringSetAsync(basket.Id.ToString(), serializedBasket, TimeSpan.FromDays(30));

                if (!created)
                {
                    _logger.LogWarning("Redis failed to persist basket {BasketId}.", basket.Id);
                    return null;
                }

                return await GetBasketAsync(basket.Id);
            }
            catch (RedisException ex)
            {
                _logger.LogError(ex, "Redis error while updating basket {BasketId}.", basket.Id);
                return null;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to serialize basket {BasketId} for Redis.", basket.Id);
                return null;
            }
        }

        public async Task<bool> DeleteBasketAsync(Guid basketId)
        {
            try
            {
                if (!_redis.IsConnected)
                {
                    _logger.LogWarning("Redis connection unavailable while deleting basket {BasketId}.", basketId);
                    return false;
                }

                return await _database.KeyDeleteAsync(basketId.ToString());
            }
            catch (RedisException ex)
            {
                _logger.LogError(ex, "Redis error while deleting basket {BasketId}.", basketId);
                return false;
            }
        }
    }
}