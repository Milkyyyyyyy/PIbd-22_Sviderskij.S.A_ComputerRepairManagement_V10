namespace ComputerRepairManagement.Repositories
{
    public interface IPartMovementRepository
    {
        PartMovement? GetById(int id);
        IEnumerable<PartMovement> GetByPartId(int partId);
        IEnumerable<PartMovement> GetByOperationId(int operationId);
        IEnumerable<PartMovement> GetByPeriod(DateTime from, DateTime to);
        void Add(PartMovement movement);
    }
}
