namespace ComputerRepairManagement.Repositories
{
    public interface IFinishedWarehouseRepository
    {
        IEnumerable<FinishedWarehouse> GetAll();
        FinishedWarehouse? GetById(int id);
        void Add(FinishedWarehouse warehouse);
        void Update(FinishedWarehouse warehouse);
    }
}
