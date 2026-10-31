namespace ComputerRepairManagement.Repositories.Stubs
{
    public class PartMovementRepositoryStub : IPartMovementRepository
    {
        public PartMovement? GetById(int id) => throw new NotImplementedException();
        public IEnumerable<PartMovement> GetByPartId(int partId) => throw new NotImplementedException();
        public IEnumerable<PartMovement> GetByOperationId(int operationId) => throw new NotImplementedException();
        public IEnumerable<PartMovement> GetByPeriod(DateTime from, DateTime to) => throw new NotImplementedException();
        public void Add(PartMovement movement) => throw new NotImplementedException();
    }
}
