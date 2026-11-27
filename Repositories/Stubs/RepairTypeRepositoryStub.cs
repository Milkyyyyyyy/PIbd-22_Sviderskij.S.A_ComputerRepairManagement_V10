namespace ComputerRepairManagement.Repositories.Stubs
{
    public class RepairTypeRepositoryStub : IRepairTypeRepository
    {
        private readonly List<RepairType> _repairTypes = new();

        public IEnumerable<RepairType> GetAll() => _repairTypes.ToList();

        public RepairType? GetById(int id) => _repairTypes.FirstOrDefault(repairType => repairType.Id == id);

        public void Create(RepairType entity) => _repairTypes.Add(entity);

        public void Update(RepairType entity)
        {
            var index = _repairTypes.FindIndex(existing => existing.Id == entity.Id);
            if (index >= 0)
            {
                _repairTypes[index] = entity;
                return;
            }

            _repairTypes.Add(entity);
        }

        public void Delete(int id) => _repairTypes.RemoveAll(repairType => repairType.Id == id);
    }
}
