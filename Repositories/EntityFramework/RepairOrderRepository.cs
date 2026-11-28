using System.Data;
using ComputerRepairManagement.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairManagement.Repositories.EntityFramework
{
    internal sealed class RepairOrderRepository(Func<DataContext> createContext, ILogger logger)
        : ReadRepository<RepairOrder>(createContext, logger), IRepairOrderRepository
    {
        public IEnumerable<RepairOrder> GetByDeviceId(int deviceId) => Read(nameof(GetByDeviceId), new { deviceId },
            (_, query) => query.Where(order => order.DeviceId == deviceId));

        public IEnumerable<RepairOrder> GetByStatus(OrderStatus status) => Read(nameof(GetByStatus), new { status },
            (_, query) => query.Where(order => order.Status == status));

        public IEnumerable<RepairOrder> GetByPeriod(DateTime from, DateTime to) =>
            Read(nameof(GetByPeriod), new { from, to },
                (_, query) => query.Where(order => order.AcceptedAt >= from && order.AcceptedAt <= to));

        public void Add(RepairOrder order) => Write(nameof(Add), order, Insert);

        public void Update(RepairOrder order)
        {
            Write(nameof(Update), order, (context, entity) =>
            {
                if (entity.Status != OrderStatus.Issued)
                {
                    return Replace(context, entity);
                }

                using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);
                var removedAt = DateTime.Now;
                var activeHistory = context.StorageHistories
                    .Where(history => history.OrderId == entity.Id && history.RemovedAt == null).ToList();
                foreach (var history in activeHistory)
                {
                    history.MarkRemoved(removedAt);
                }

                var changes = Replace(context, entity);
                transaction.Commit();
                return changes;
            });
        }
    }
}
