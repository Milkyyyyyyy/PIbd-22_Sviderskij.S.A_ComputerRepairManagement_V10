namespace ComputerRepairManagement.Repositories
{
    public interface ICrudRepository<T>
    {
        IEnumerable<T> GetAll();
        T? GetById(int id);
        void Create(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}
