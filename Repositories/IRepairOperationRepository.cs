namespace ComputerRepairManagement.Repositories
{
    public interface IRepairOperationRepository
    {
        IEnumerable<RepairOperation> GetAll();
        RepairOperation? GetById(int id);
        IEnumerable<RepairOperation> GetByOrderId(int orderId);
        IEnumerable<RepairOperation> GetByMasterId(int masterId);
        IEnumerable<RepairOperation> GetByPeriod(DateTime from, DateTime to);
        void Add(RepairOperation operation);
    }
}
