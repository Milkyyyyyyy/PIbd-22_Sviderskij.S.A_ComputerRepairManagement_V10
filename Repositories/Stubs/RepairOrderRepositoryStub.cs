namespace ComputerRepairManagement.Repositories.Stubs
{
    public class RepairOrderRepositoryStub : IRepairOrderRepository
    {
        public RepairOrder? GetById(int id) => throw new NotImplementedException();
        public IEnumerable<RepairOrder> GetByDeviceId(int deviceId) => throw new NotImplementedException();
        public IEnumerable<RepairOrder> GetByStatus(OrderStatus status) => throw new NotImplementedException();
        public IEnumerable<RepairOrder> GetByPeriod(DateTime from, DateTime to) => throw new NotImplementedException();
        public void Add(RepairOrder order) => throw new NotImplementedException();
        public void Update(RepairOrder order) => throw new NotImplementedException();
    }
}
