namespace ComputerRepairManagement.Repositories
{
    public interface IDeviceRepository
    {
        Device? GetById(int id);
        IEnumerable<Device> GetByClientId(int clientId);
        void Add(Device device);
        void Update(Device device);
    }
}
