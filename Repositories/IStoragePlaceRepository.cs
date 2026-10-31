namespace ComputerRepairManagement.Repositories
{
    public interface IStoragePlaceRepository
    {
        StoragePlace? GetById(int id);
        IEnumerable<StoragePlace> GetByWarehouseId(int warehouseId);
        IEnumerable<StoragePlace> GetFreeByWarehouseId(int warehouseId);
        void Add(StoragePlace place);
    }
}
