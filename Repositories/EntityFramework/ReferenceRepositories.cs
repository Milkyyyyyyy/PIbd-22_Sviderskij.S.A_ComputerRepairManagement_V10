using System.Data;
using ComputerRepairManagement.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairManagement.Repositories.EntityFramework
{
    internal sealed class ClientRepository(Func<DataContext> createContext, ILogger logger)
        : CrudRepository<Client>(createContext, logger), IClientRepository
    {
    }

    internal sealed class MasterRepository(Func<DataContext> createContext, ILogger logger)
        : CrudRepository<Master>(createContext, logger), IMasterRepository
    {
    }

    internal sealed class RepairTypeRepository(Func<DataContext> createContext, ILogger logger)
        : CrudRepository<RepairType>(createContext, logger), IRepairTypeRepository
    {
    }

    internal sealed class PartRepository(Func<DataContext> createContext, ILogger logger)
        : CrudRepository<Part>(createContext, logger), IPartRepository
    {
    }

    internal sealed class DeviceRepository(Func<DataContext> createContext, ILogger logger)
        : CrudRepository<Device>(createContext, logger), IDeviceRepository
    {
        public IEnumerable<Device> GetByClientId(int clientId) => Read(nameof(GetByClientId), new { clientId },
            (_, query) => query.Where(device => device.ClientId == clientId));
    }

    internal sealed class FinishedWarehouseRepository(Func<DataContext> createContext, ILogger logger)
        : CrudRepository<FinishedWarehouse>(createContext, logger), IFinishedWarehouseRepository
    {
        public override void Create(FinishedWarehouse warehouse) =>
            Write(nameof(Create), warehouse, (context, entity) => SaveWarehouse(context, entity, creating: true));

        public override void Update(FinishedWarehouse warehouse) =>
            Write(nameof(Update), warehouse, (context, entity) => SaveWarehouse(context, entity, creating: false));

        private static int SaveWarehouse(DataContext context, FinishedWarehouse warehouse, bool creating)
        {
            using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);
            var existingNumbers = creating
                ? new HashSet<int>()
                : context.StoragePlaces.Where(place => place.WarehouseId == warehouse.Id)
                    .Select(place => place.PlaceNumber).ToHashSet();

            if (existingNumbers.Any(number => number > warehouse.Capacity))
            {
                throw new InvalidOperationException("Нельзя уменьшить количество мест ниже уже созданных номеров.");
            }

            var changes = creating ? Insert(context, warehouse) : Replace(context, warehouse);
            var newPlaces = Enumerable.Range(1, warehouse.Capacity)
                .Where(number => !existingNumbers.Contains(number))
                .Select(number => StoragePlace.Create(0, warehouse.Id, number));
            context.StoragePlaces.AddRange(newPlaces);
            changes += context.SaveChanges();
            transaction.Commit();
            return changes;
        }
    }

    internal sealed class StoragePlaceRepository(Func<DataContext> createContext, ILogger logger)
        : CrudRepository<StoragePlace>(createContext, logger), IStoragePlaceRepository
    {
        public IEnumerable<StoragePlace> GetByWarehouseId(int warehouseId) => Read(nameof(GetByWarehouseId),
            new { warehouseId }, (_, query) => query.Where(place => place.WarehouseId == warehouseId));

        public IEnumerable<StoragePlace> GetFreeByWarehouseId(int warehouseId) => Read(nameof(GetFreeByWarehouseId),
            new { warehouseId }, (context, query) => query.Where(place => place.WarehouseId == warehouseId
                && !context.StorageHistories.Any(history => history.PlaceId == place.Id && history.RemovedAt == null)));
    }
}
