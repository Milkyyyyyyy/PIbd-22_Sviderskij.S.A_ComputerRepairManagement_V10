namespace ComputerRepairManagement.Repositories.Stubs
{
    public class PartMovementRepositoryStub : IPartMovementRepository
    {
        private readonly List<PartMovement> _movements = new();

        public IEnumerable<PartMovement> GetAll() => _movements.ToList();

        public PartMovement? GetById(int id) =>
            _movements.FirstOrDefault(movement => movement.Id == id);

        public IEnumerable<PartMovement> GetByPartId(int partId) =>
            _movements.Where(movement => movement.PartId == partId).ToList();

        public IEnumerable<PartMovement> GetByWarehouseId(int warehouseId) =>
            _movements.Where(movement => movement.WarehouseId == warehouseId).ToList();

        public IEnumerable<PartMovement> GetByOperationId(int operationId) =>
            _movements.Where(movement => movement.OperationId == operationId).ToList();

        public IEnumerable<PartMovement> GetByPeriod(DateTime from, DateTime to) =>
            _movements.Where(movement => movement.MovementDate >= from && movement.MovementDate <= to).ToList();

        public void Add(PartMovement movement) => _movements.Add(movement);
    }
}
