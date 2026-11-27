using ComputerRepairManagement.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairManagement.Repositories.EntityFramework
{
    internal abstract class CrudRepository<T>(Func<DataContext> createContext, ILogger logger)
        : ReadRepository<T>(createContext, logger), ICrudRepository<T> where T : class
    {
        public virtual void Create(T entity) => Write(nameof(Create), entity, Insert);

        public virtual void Update(T entity) => Write(nameof(Update), entity, Replace);

        public void Delete(int id)
        {
            Write(nameof(Delete), new { Id = id }, context =>
            {
                var entity = context.Set<T>().Find(id);
                if (entity is null)
                {
                    return 0;
                }

                context.Remove(entity);
                return context.SaveChanges();
            });
        }
    }
}
