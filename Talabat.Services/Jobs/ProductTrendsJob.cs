using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;

namespace TalabatAPI.Jobs
{
    public class ProductTrendsJob
    {
        private readonly IGenericRepository<OrderItem> _orderItemRepo;
        private readonly IDatabase _redis;
        private readonly ILogger<ProductTrendsJob> _logger;

        public ProductTrendsJob(
            IGenericRepository<OrderItem> orderItemRepo,
            IConnectionMultiplexer redisMultiplexer,
            ILogger<ProductTrendsJob> logger)
        {
            _orderItemRepo = orderItemRepo;
            _redis = redisMultiplexer.GetDatabase();
            _logger = logger;
        }

        public async Task CalculateTrendingProductsAsync()
        {
            try
            {
                var topProducts = await _orderItemRepo.GetQueryable()
                    .GroupBy(oi => new { oi.ItemOrdered.ProductId, oi.ItemOrdered.ProductName })
                    .Select(g => new ProductTrendDto
                    {
                        ProductId = g.Key.ProductId,
                        ProductName = g.Key.ProductName,
                        TotalSold = g.Sum(oi => oi.Quantity)
                    })
                    .OrderByDescending(p => p.TotalSold)
                    .Take(10)
                    .ToListAsync();

                var serializedTrends = JsonSerializer.Serialize(topProducts);
                await _redis.StringSetAsync("trending_products", serializedTrends, TimeSpan.FromDays(1));

                _logger.LogInformation("ProductTrendsJob: Cached {Count} trending products.", topProducts.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductTrendsJob failed with an unexpected error.");
                throw;
            }
        }
    }

    public class ProductTrendDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int TotalSold { get; set; }
    }
}