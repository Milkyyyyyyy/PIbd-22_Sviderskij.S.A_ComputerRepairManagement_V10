using System.Data;
using ComputerRepairManagement.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairManagement.Repositories.EntityFramework
{
    internal sealed class StorageHistoryRepository(Func<DataContext> createContext, ILogger logger)
        : ReadRepository<StorageHistory>(createContext, logger), IStorageHistoryRepository
    {
        public StorageHistory? GetActiveByPlaceId(int placeId) => Read(nameof(GetActiveByPlaceId), new { placeId },
            (_, query) => query.Where(history => history.PlaceId == placeId && history.RemovedAt == null).Take(1))
            .SingleOrDefault();

        public IEnumerable<StorageHistory> GetByOrderId(int orderId) => Read(nameof(GetByOrderId), new { orderId },
            (_, query) => query.Where(history => history.OrderId == orderId));

        public void Add(StorageHistory history) =>
            Write(nameof(Add), history, (context, entity) => SaveHistory(context, entity, Insert));

        public void Update(StorageHistory history) =>
            Write(nameof(Update), history, (context, entity) => SaveHistory(context, entity, Replace));

        public void Close(int id, DateTime removedAt)
        {
            Write(nameof(Close), new { Id = id, removedAt }, context =>
            {
                var history = context.StorageHistories.Find(id);
                if (history is null)
                {
                    return 0;
                }

                history.MarkRemoved(removedAt);
                return context.SaveChanges();
            });
        }

        private static int SaveHistory(DataContext context, StorageHistory history,
            Func<DataContext, StorageHistory, int> save)
        {
            if (history.RemovedAt.HasValue)
            {
                return save(context, history);
            }

            using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);
            if (context.RepairOrders.Any(order => order.Id == history.OrderId && order.Status == OrderStatus.Issued))
            {
                throw new InvalidOperationException("Выданную технику нельзя разместить на складе.");
            }

            var changes = save(context, history);
            transaction.Commit();
            return changes;
        }
    }
}
