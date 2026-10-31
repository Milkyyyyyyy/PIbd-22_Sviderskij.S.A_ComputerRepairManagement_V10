namespace ComputerRepairManagement.Repositories.Stubs
{
    public class DeviceRepositoryStub : IDeviceRepository
    {
        public Device? GetById(int id) => throw new NotImplementedException();
        public IEnumerable<Device> GetByClientId(int clientId) => throw new NotImplementedException();
        public void Add(Device device) => throw new NotImplementedException();
        public void Update(Device device) => throw new NotImplementedException();
    }
}
