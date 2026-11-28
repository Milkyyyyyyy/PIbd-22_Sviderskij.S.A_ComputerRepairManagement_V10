namespace ComputerRepairManagement.Repositories
{
    public interface IRepairOrderRepository
    {
        IEnumerable<RepairOrder> GetAll();
        RepairOrder? GetById(int id);
        IEnumerable<RepairOrder> GetByDeviceId(int deviceId);
        IEnumerable<RepairOrder> GetByStatus(OrderStatus status);
        IEnumerable<RepairOrder> GetByPeriod(DateTime from, DateTime to);
        void Add(RepairOrder order);
        void Update(RepairOrder order);
    }
}
