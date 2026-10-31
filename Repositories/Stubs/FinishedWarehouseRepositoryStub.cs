namespace ComputerRepairManagement.Repositories.Stubs
{
    public class FinishedWarehouseRepositoryStub : IFinishedWarehouseRepository
    {
        public IEnumerable<FinishedWarehouse> GetAll() => throw new NotImplementedException();
        public FinishedWarehouse? GetById(int id) => throw new NotImplementedException();
        public void Add(FinishedWarehouse warehouse) => throw new NotImplementedException();
        public void Update(FinishedWarehouse warehouse) => throw new NotImplementedException();
    }
}
