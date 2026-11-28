using ComputerRepairManagement.Data;
using Serilog;

namespace ComputerRepairManagement.Repositories.EntityFramework
{
    internal sealed class RepairOperationRepository(Func<DataContext> createContext, ILogger logger)
        : ReadRepository<RepairOperation>(createContext, logger), IRepairOperationRepository
    {
        public IEnumerable<RepairOperation> GetByOrderId(int orderId) => Read(nameof(GetByOrderId), new { orderId },
            (_, query) => query.Where(operation => operation.OrderId == orderId));

        public IEnumerable<RepairOperation> GetByMasterId(int masterId) => Read(nameof(GetByMasterId), new { masterId },
            (_, query) => query.Where(operation => operation.MasterId == masterId));

        public IEnumerable<RepairOperation> GetByPeriod(DateTime from, DateTime to) =>
            Read(nameof(GetByPeriod), new { from, to },
                (_, query) => query.Where(operation => operation.PerformedAt >= from && operation.PerformedAt <= to));

        public void Add(RepairOperation operation) => Write(nameof(Add), operation, Insert);
    }
}
