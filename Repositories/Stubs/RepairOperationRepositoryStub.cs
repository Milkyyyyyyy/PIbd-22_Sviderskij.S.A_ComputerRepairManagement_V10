namespace ComputerRepairManagement.Repositories.Stubs
{
    public class RepairOperationRepositoryStub : IRepairOperationRepository
    {
        public RepairOperation? GetById(int id) => throw new NotImplementedException();
        public IEnumerable<RepairOperation> GetByOrderId(int orderId) => throw new NotImplementedException();
        public IEnumerable<RepairOperation> GetByMasterId(int masterId) => throw new NotImplementedException();
        public IEnumerable<RepairOperation> GetByPeriod(DateTime from, DateTime to) => throw new NotImplementedException();
        public void Add(RepairOperation operation) => throw new NotImplementedException();
    }
}
