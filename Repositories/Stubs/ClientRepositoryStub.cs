namespace ComputerRepairManagement.Repositories.Stubs
{
    public class ClientRepositoryStub : IClientRepository
    {
        private readonly List<Client> _clients = new();

        public IEnumerable<Client> GetAll() => _clients.ToList();

        public Client? GetById(int id) => _clients.FirstOrDefault(client => client.Id == id);

        public void Create(Client client) => _clients.Add(client);

        public void Update(Client client)
        {
            var index = _clients.FindIndex(existing => existing.Id == client.Id);
            if (index >= 0)
            {
                _clients[index] = client;
                return;
            }

            _clients.Add(client);
        }

        public void Delete(int id) => _clients.RemoveAll(client => client.Id == id);
    }
}
