using System.Data;
using ComputerRepairManagement.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairManagement.Repositories.EntityFramework
{
    internal sealed class PartMovementRepository(Func<DataContext> createContext, ILogger logger)
        : ReadRepository<PartMovement>(createContext, logger), IPartMovementRepository
    {
        public IEnumerable<PartMovement> GetByPartId(int partId) => Read(nameof(GetByPartId), new { partId },
            (_, query) => query.Where(movement => movement.PartId == partId));

        public IEnumerable<PartMovement> GetByWarehouseId(int warehouseId) => Read(nameof(GetByWarehouseId),
            new { warehouseId }, (_, query) => query.Where(movement => movement.WarehouseId == warehouseId));

        public IEnumerable<PartMovement> GetByOperationId(int operationId) => Read(nameof(GetByOperationId),
            new { operationId }, (_, query) => query.Where(movement => movement.OperationId == operationId));

        public IEnumerable<PartMovement> GetByPeriod(DateTime from, DateTime to) =>
            Read(nameof(GetByPeriod), new { from, to },
                (_, query) => query.Where(movement => movement.MovementDate >= from && movement.MovementDate <= to));

        public void Add(PartMovement movement)
        {
            Write(nameof(Add), movement, (context, entity) =>
            {
                using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);
                if (entity.MovementType == MovementType.Outgoing)
                {
                    var stock = context.PartMovements
                        .Where(item => item.PartId == entity.PartId && item.WarehouseId == entity.WarehouseId)
                        .Sum(item => item.MovementType == MovementType.Incoming ? (long)item.Quantity : -item.Quantity);

                    if (stock < entity.Quantity)
                    {
                        throw new InvalidOperationException($"Недостаточно запчастей на складе. Доступный остаток: {stock}.");
                    }
                }

                var changes = Insert(context, entity);
                transaction.Commit();
                return changes;
            });
        }
    }
}
