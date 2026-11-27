namespace ComputerRepairManagement.Repositories.Stubs
{
    public class StorageHistoryRepositoryStub : IStorageHistoryRepository
    {
        private readonly List<StorageHistory> _history = new();

        public IEnumerable<StorageHistory> GetAll() => _history.ToList();

        public StorageHistory? GetById(int id) => _history.FirstOrDefault(record => record.Id == id);

        public StorageHistory? GetActiveByPlaceId(int placeId) =>
            _history.FirstOrDefault(record => record.PlaceId == placeId && record.RemovedAt == null);

        public IEnumerable<StorageHistory> GetByOrderId(int orderId) =>
            _history.Where(record => record.OrderId == orderId).ToList();

        public void Add(StorageHistory history) => _history.Add(history);

        public void Update(StorageHistory history)
        {
            var index = _history.FindIndex(record => record.Id == history.Id);
            if (index >= 0)
            {
                _history[index] = history;
                return;
            }

            _history.Add(history);
        }

        public void Close(int id, DateTime removedAt)
        {
            var index = _history.FindIndex(record => record.Id == id);
            if (index < 0)
            {
                return;
            }

            var record = _history[index];
            _history[index] = StorageHistory.Create(
                record.Id,
                record.OrderId,
                record.PlaceId,
                record.StoredAt,
                removedAt);
        }
    }
}
