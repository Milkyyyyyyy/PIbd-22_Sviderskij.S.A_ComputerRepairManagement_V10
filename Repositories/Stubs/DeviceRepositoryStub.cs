namespace ComputerRepairManagement.Repositories.Stubs
{
    public class DeviceRepositoryStub : IDeviceRepository
    {
        private readonly List<Device> _devices = new();

        public IEnumerable<Device> GetAll() => _devices.ToList();

        public Device? GetById(int id) => _devices.FirstOrDefault(device => device.Id == id);

        public IEnumerable<Device> GetByClientId(int clientId) =>
            _devices.Where(device => device.ClientId == clientId).ToList();

        public void Create(Device device) => _devices.Add(device);

        public void Update(Device device)
        {
            var index = _devices.FindIndex(existing => existing.Id == device.Id);
            if (index >= 0)
            {
                _devices[index] = device;
                return;
            }

            _devices.Add(device);
        }

        public void Delete(int id) => _devices.RemoveAll(device => device.Id == id);
    }
}
