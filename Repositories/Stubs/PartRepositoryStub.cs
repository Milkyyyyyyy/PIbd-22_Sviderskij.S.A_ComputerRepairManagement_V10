namespace ComputerRepairManagement.Repositories.Stubs
{
    public class PartRepositoryStub : IPartRepository
    {
        private readonly List<Part> _parts = new();

        public IEnumerable<Part> GetAll() => _parts.ToList();

        public Part? GetById(int id) => _parts.FirstOrDefault(part => part.Id == id);

        public void Create(Part entity) => _parts.Add(entity);

        public void Update(Part entity)
        {
            var index = _parts.FindIndex(existing => existing.Id == entity.Id);
            if (index >= 0)
            {
                _parts[index] = entity;
                return;
            }

            _parts.Add(entity);
        }

        public void Delete(int id) => _parts.RemoveAll(part => part.Id == id);
    }
}
