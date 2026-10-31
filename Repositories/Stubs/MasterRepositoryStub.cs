namespace ComputerRepairManagement.Repositories.Stubs
{
    public class MasterRepositoryStub : IMasterRepository
    {
        public IEnumerable<Master> GetAll() => throw new NotImplementedException();
        public Master? GetById(int id) => throw new NotImplementedException();
        public void Create(Master entity) => throw new NotImplementedException();
        public void Update(Master entity) => throw new NotImplementedException();
        public void Delete(int id) => throw new NotImplementedException();
    }
}
