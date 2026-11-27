namespace ComputerRepairManagement.Repositories
{
    public interface IStorageHistoryRepository
    {
        IEnumerable<StorageHistory> GetAll();
        StorageHistory? GetById(int id);
        StorageHistory? GetActiveByPlaceId(int placeId);
        IEnumerable<StorageHistory> GetByOrderId(int orderId);
        void Add(StorageHistory history);
        void Update(StorageHistory history);
        void Close(int id, DateTime removedAt);
    }
}
