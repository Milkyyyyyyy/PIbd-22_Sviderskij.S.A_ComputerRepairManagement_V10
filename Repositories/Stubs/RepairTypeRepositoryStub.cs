namespace ComputerRepairManagement.Repositories.Stubs
{
    public class RepairTypeRepositoryStub : IRepairTypeRepository
    {
        public IEnumerable<RepairType> GetAll() => throw new NotImplementedException();
        public RepairType? GetById(int id) => throw new NotImplementedException();
        public void Create(RepairType entity) => throw new NotImplementedException();
        public void Update(RepairType entity) => throw new NotImplementedException();
        public void Delete(int id) => throw new NotImplementedException();
    }
}
