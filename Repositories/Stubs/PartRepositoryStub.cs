namespace ComputerRepairManagement.Repositories.Stubs
{
    public class PartRepositoryStub : IPartRepository
    {
        public IEnumerable<Part> GetAll() => throw new NotImplementedException();
        public Part? GetById(int id) => throw new NotImplementedException();
        public void Create(Part entity) => throw new NotImplementedException();
        public void Update(Part entity) => throw new NotImplementedException();
        public void Delete(int id) => throw new NotImplementedException();
    }
}
