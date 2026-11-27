namespace ComputerRepairManagement.Repositories.Stubs
{
    public class StoragePlaceRepositoryStub : IStoragePlaceRepository
    {
        private readonly List<StoragePlace> _places = new();
        private readonly IStorageHistoryRepository _history;

        public StoragePlaceRepositoryStub(IStorageHistoryRepository history)
        {
            _history = history;
        }

        public IEnumerable<StoragePlace> GetAll() => _places.ToList();

        public StoragePlace? GetById(int id) => _places.FirstOrDefault(place => place.Id == id);

        public IEnumerable<StoragePlace> GetByWarehouseId(int warehouseId) =>
            _places.Where(place => place.WarehouseId == warehouseId).ToList();

        public IEnumerable<StoragePlace> GetFreeByWarehouseId(int warehouseId) =>
            _places
                .Where(place => place.WarehouseId == warehouseId)
                .Where(place => _history.GetActiveByPlaceId(place.Id) is null)
                .ToList();

        public void Create(StoragePlace entity) => _places.Add(entity);

        public void Update(StoragePlace entity)
        {
            var index = _places.FindIndex(existing => existing.Id == entity.Id);
            if (index >= 0)
            {
                _places[index] = entity;
                return;
            }

            _places.Add(entity);
        }

        public void Delete(int id) => _places.RemoveAll(place => place.Id == id);
    }
}
