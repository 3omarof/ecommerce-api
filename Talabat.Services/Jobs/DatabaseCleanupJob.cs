using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;

namespace TalabatAPI.Jobs
{
    public class DatabaseCleanupJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly ILogger<DatabaseCleanupJob> _logger;

        public DatabaseCleanupJob(
            IUnitOfWork unitOfWork,
            IGenericRepository<Order> orderRepo,
            ILogger<DatabaseCleanupJob> logger)
        {
            _unitOfWork = unitOfWork;
            _orderRepo = orderRepo;
            _logger = logger;
        }

        public async Task CleanArchivedOrdersAsync()
        {
            try
            {
                var cutoffDate = DateTimeOffset.UtcNow.AddDays(-30);
                var allOrders = await _orderRepo.GetAllAsync();
                var staleOrders = allOrders
                    .Where(o => o.Status == OrderStatus.Cancelled && o.OrderDate < cutoffDate)
                    .ToList();

                if (!staleOrders.Any())
                {
                    _logger.LogInformation("DatabaseCleanupJob: No stale cancelled orders found.");
                    return;
                }

                foreach (var order in staleOrders)
                    _orderRepo.Delete(order);

                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("DatabaseCleanupJob: Archived {Count} stale cancelled orders.", staleOrders.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DatabaseCleanupJob failed with an unexpected error.");
                throw;
            }
        }
    }
}
