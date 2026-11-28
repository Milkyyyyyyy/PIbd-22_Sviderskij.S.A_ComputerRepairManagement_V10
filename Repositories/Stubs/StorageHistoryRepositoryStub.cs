namespace ComputerRepairManagement.Repositories.Stubs
{
    public class StorageHistoryRepositoryStub : IStorageHistoryRepository
    {
        public StorageHistory? GetById(int id) => throw new NotImplementedException();
        public StorageHistory? GetActiveByPlaceId(int placeId) => throw new NotImplementedException();
        public IEnumerable<StorageHistory> GetByOrderId(int orderId) => throw new NotImplementedException();
        public void Add(StorageHistory history) => throw new NotImplementedException();
        public void Close(int id, DateTime removedAt) => throw new NotImplementedException();
    }
}
