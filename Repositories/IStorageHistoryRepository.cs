namespace ComputerRepairManagement.Repositories
{
    public interface IStorageHistoryRepository
    {
        StorageHistory? GetById(int id);
        StorageHistory? GetActiveByPlaceId(int placeId);
        IEnumerable<StorageHistory> GetByOrderId(int orderId);
        void Add(StorageHistory history);
        void Close(int id, DateTime removedAt);
    }
}
