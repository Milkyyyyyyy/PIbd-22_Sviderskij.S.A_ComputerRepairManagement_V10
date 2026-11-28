namespace ComputerRepairManagement.Repositories
{
    public interface IStoragePlaceRepository : ICrudRepository<StoragePlace>
    {
        IEnumerable<StoragePlace> GetByWarehouseId(int warehouseId);
        IEnumerable<StoragePlace> GetFreeByWarehouseId(int warehouseId);
    }
}
