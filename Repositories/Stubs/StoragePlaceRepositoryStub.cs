namespace ComputerRepairManagement.Repositories.Stubs
{
    public class StoragePlaceRepositoryStub : IStoragePlaceRepository
    {
        public StoragePlace? GetById(int id) => throw new NotImplementedException();
        public IEnumerable<StoragePlace> GetByWarehouseId(int warehouseId) => throw new NotImplementedException();
        public IEnumerable<StoragePlace> GetFreeByWarehouseId(int warehouseId) => throw new NotImplementedException();
        public void Add(StoragePlace place) => throw new NotImplementedException();
    }
}
