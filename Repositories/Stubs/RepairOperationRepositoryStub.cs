namespace ComputerRepairManagement.Repositories.Stubs
{
    public class RepairOperationRepositoryStub : IRepairOperationRepository
    {
        private readonly List<RepairOperation> _operations = new();

        public IEnumerable<RepairOperation> GetAll() => _operations.ToList();

        public RepairOperation? GetById(int id) =>
            _operations.FirstOrDefault(operation => operation.Id == id);

        public IEnumerable<RepairOperation> GetByOrderId(int orderId) =>
            _operations.Where(operation => operation.OrderId == orderId).ToList();

        public IEnumerable<RepairOperation> GetByMasterId(int masterId) =>
            _operations.Where(operation => operation.MasterId == masterId).ToList();

        public IEnumerable<RepairOperation> GetByPeriod(DateTime from, DateTime to) =>
            _operations.Where(operation => operation.PerformedAt >= from && operation.PerformedAt <= to).ToList();

        public void Add(RepairOperation operation) => _operations.Add(operation);
    }
}
