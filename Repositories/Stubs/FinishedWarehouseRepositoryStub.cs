namespace ComputerRepairManagement.Repositories.Stubs
{
    public class FinishedWarehouseRepositoryStub : IFinishedWarehouseRepository
    {
        private readonly List<FinishedWarehouse> _warehouses = new();

        public IEnumerable<FinishedWarehouse> GetAll() => _warehouses.ToList();

        public FinishedWarehouse? GetById(int id) =>
            _warehouses.FirstOrDefault(warehouse => warehouse.Id == id);

        public void Create(FinishedWarehouse entity) => _warehouses.Add(entity);

        public void Update(FinishedWarehouse entity)
        {
            var index = _warehouses.FindIndex(existing => existing.Id == entity.Id);
            if (index >= 0)
            {
                _warehouses[index] = entity;
                return;
            }

            _warehouses.Add(entity);
        }

        public void Delete(int id) => _warehouses.RemoveAll(warehouse => warehouse.Id == id);
    }
}
