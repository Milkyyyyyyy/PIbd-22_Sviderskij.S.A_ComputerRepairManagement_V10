namespace ComputerRepairManagement.Repositories.Stubs
{
    public class RepairOrderRepositoryStub : IRepairOrderRepository
    {
        private readonly List<RepairOrder> _orders = new();

        public IEnumerable<RepairOrder> GetAll() => _orders.ToList();

        public RepairOrder? GetById(int id) => _orders.FirstOrDefault(order => order.Id == id);

        public IEnumerable<RepairOrder> GetByDeviceId(int deviceId) =>
            _orders.Where(order => order.DeviceId == deviceId).ToList();

        public IEnumerable<RepairOrder> GetByStatus(OrderStatus status) =>
            _orders.Where(order => order.Status == status).ToList();

        public IEnumerable<RepairOrder> GetByPeriod(DateTime from, DateTime to) =>
            _orders.Where(order => order.AcceptedAt >= from && order.AcceptedAt <= to).ToList();

        public void Add(RepairOrder order) => _orders.Add(order);

        public void Update(RepairOrder order)
        {
            var index = _orders.FindIndex(existing => existing.Id == order.Id);
            if (index >= 0)
            {
                _orders[index] = order;
                return;
            }

            _orders.Add(order);
        }
    }
}
