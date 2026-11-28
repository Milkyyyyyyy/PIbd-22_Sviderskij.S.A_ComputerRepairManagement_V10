namespace ComputerRepairManagement.Repositories.Stubs
{
    public class ClientRepositoryStub : IClientRepository
    {
        public IEnumerable<Client> GetAll() => throw new NotImplementedException();
        public Client? GetById(int id) => throw new NotImplementedException();
        public void Add(Client client) => throw new NotImplementedException();
        public void Update(Client client) => throw new NotImplementedException();
    }
}
