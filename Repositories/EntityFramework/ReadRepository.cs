using ComputerRepairManagement.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairManagement.Repositories.EntityFramework
{
    internal abstract class ReadRepository<T>(Func<DataContext> createContext, ILogger logger)
        where T : class
    {
        private readonly ILogger _logger = logger.ForContext("Entity", typeof(T).Name);

        public IEnumerable<T> GetAll() => Read(nameof(GetAll), null, (_, query) => query);

        public T? GetById(int id) => Read(nameof(GetById), new { Id = id },
            (_, query) => query.Where(entity => EF.Property<int>(entity, "Id") == id).Take(1))
            .SingleOrDefault();

        protected T[] Read(string operation, object? filters,
            Func<DataContext, IQueryable<T>, IQueryable<T>> buildQuery)
        {
            return Execute(operation, filters, context =>
            {
                var source = context.Set<T>().AsNoTracking().OrderBy(entity => EF.Property<int>(entity, "Id"));
                var result = buildQuery(context, source).ToArray();
                _logger.Information("{Operation} завершена, записей: {Count}", operation, result.Length);
                return result;
            });
        }

        protected void Write(string operation, T entity, Func<DataContext, T, int> save)
        {
            var input = typeof(T).GetProperties()
                .Where(property => (Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType).IsValueType)
                .ToDictionary(property => property.Name, property => property.GetValue(entity));

            Execute(operation, input, context =>
            {
                var changes = save(context, entity);
                var id = context.Entry(entity).Property<int>("Id").CurrentValue;
                _logger.Information("{Operation} завершена, ID {Id}, сохранено записей: {Count}", operation, id, changes);
                return changes;
            });
        }

        protected void Write(string operation, object input, Func<DataContext, int> save)
        {
            Execute(operation, input, context =>
            {
                var changes = save(context);
                _logger.Information("{Operation} завершена, сохранено записей: {Count}", operation, changes);
                return changes;
            });
        }

        protected static int Insert(DataContext context, T entity)
        {
            context.Entry(entity).State = EntityState.Added;
            return context.SaveChanges();
        }

        protected static int Replace(DataContext context, T entity)
        {
            context.Entry(entity).State = EntityState.Modified;
            return context.SaveChanges();
        }

        private TResult Execute<TResult>(string operation, object? input, Func<DataContext, TResult> execute)
        {
            _logger.Information("{Operation}, входные данные: {@Input}", operation, input);
            try
            {
                using var context = createContext();
                return execute(context);
            }
            catch (Exception exception)
            {
                _logger.Error(exception, "{Operation} завершилась ошибкой", operation);
                throw;
            }
        }
    }
}
