namespace ComputerRepairManagement.Repositories
{
    public interface IPartMovementRepository
    {
        IEnumerable<PartMovement> GetAll();
        PartMovement? GetById(int id);
        IEnumerable<PartMovement> GetByPartId(int partId);
        IEnumerable<PartMovement> GetByWarehouseId(int warehouseId);
        IEnumerable<PartMovement> GetByOperationId(int operationId);
        IEnumerable<PartMovement> GetByPeriod(DateTime from, DateTime to);
        void Add(PartMovement movement);
    }
}
