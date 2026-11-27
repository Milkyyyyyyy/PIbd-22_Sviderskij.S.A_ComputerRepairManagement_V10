namespace ComputerRepairManagement.Repositories.Stubs
{
    public class MasterRepositoryStub : IMasterRepository
    {
        private readonly List<Master> _masters = new();

        public IEnumerable<Master> GetAll() => _masters.ToList();

        public Master? GetById(int id) => _masters.FirstOrDefault(master => master.Id == id);

        public void Create(Master entity) => _masters.Add(entity);

        public void Update(Master entity)
        {
            var index = _masters.FindIndex(existing => existing.Id == entity.Id);
            if (index >= 0)
            {
                _masters[index] = entity;
                return;
            }

            _masters.Add(entity);
        }

        public void Delete(int id) => _masters.RemoveAll(master => master.Id == id);
    }
}
