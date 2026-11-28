namespace ComputerRepairManagement.Repositories
{
    public interface IDeviceRepository : ICrudRepository<Device>
    {
        IEnumerable<Device> GetByClientId(int clientId);
    }
}
