using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Reports
{
    public class ReportService
    {
        private readonly IPartMovementRepository _movements;
        private readonly IPartRepository _parts;
        private readonly IFinishedWarehouseRepository _warehouses;
        private readonly IStoragePlaceRepository _places;
        private readonly IStorageHistoryRepository _history;
        private readonly IRepairOrderRepository _orders;
        private readonly IRepairOperationRepository _operations;
        private readonly IRepairTypeRepository _repairTypes;
        private readonly IMasterRepository _masters;

        public ReportService(
            IPartMovementRepository movements,
            IPartRepository parts,
            IFinishedWarehouseRepository warehouses,
            IStoragePlaceRepository places,
            IStorageHistoryRepository history,
            IRepairOrderRepository orders,
            IRepairOperationRepository operations,
            IRepairTypeRepository repairTypes,
            IMasterRepository masters)
        {
            _movements = movements;
            _parts = parts;
            _warehouses = warehouses;
            _places = places;
            _history = history;
            _orders = orders;
            _operations = operations;
            _repairTypes = repairTypes;
            _masters = masters;
        }

        public IReadOnlyList<StockReportRow> GetStockByWarehouse()
        {
            var warehouseNames = _warehouses
                .GetAll()
                .ToDictionary(warehouse => warehouse.Id, warehouse => warehouse.Name);
            var parts = _parts
                .GetAll()
                .ToDictionary(part => part.Id);

            return _movements
                .GetAll()
                .GroupBy(movement => new { movement.WarehouseId, movement.PartId })
                .Select(group =>
                {
                    parts.TryGetValue(group.Key.PartId, out var part);
                    return new StockReportRow(
                        warehouseNames.GetValueOrDefault(
                            group.Key.WarehouseId,
                            $"Склад {group.Key.WarehouseId}"),
                        part?.Name ?? $"Запчасть {group.Key.PartId}",
                        part?.Unit ?? string.Empty,
                        group.Sum(movement => movement.MovementType == MovementType.Incoming
                            ? movement.Quantity
                            : -movement.Quantity));
                })
                .OrderBy(row => row.WarehouseName)
                .ThenBy(row => row.PartName)
                .ToList();
        }

        public IReadOnlyList<RevenueReportRow> GetRevenueByRepairType(DateTime from, DateTime to)
        {
            var orders = GetRevenueOrders(from, to);
            var repairTypes = _repairTypes
                .GetAll()
                .ToDictionary(type => type.Id, type => type.Name);

            return _operations
                .GetAll()
                .Where(operation => orders.ContainsKey(operation.OrderId))
                .GroupBy(operation => operation.RepairTypeId)
                .Select(group => new RevenueReportRow(
                    repairTypes.GetValueOrDefault(
                        group.Key,
                        $"Вид ремонта {group.Key}"),
                    group.Count(),
                    group.Sum(operation => operation.Price)))
                .OrderByDescending(row => row.Revenue)
                .ThenBy(row => row.GroupName)
                .ToList();
        }

        public IReadOnlyList<RevenueReportRow> GetRevenueByMaster(DateTime from, DateTime to)
        {
            var orders = GetRevenueOrders(from, to);
            var masters = _masters
                .GetAll()
                .ToDictionary(master => master.Id, master => master.FullName);

            return _operations
                .GetAll()
                .Where(operation => orders.ContainsKey(operation.OrderId))
                .GroupBy(operation => operation.MasterId)
                .Select(group => new RevenueReportRow(
                    masters.GetValueOrDefault(
                        group.Key,
                        $"Мастер {group.Key}"),
                    group.Count(),
                    group.Sum(operation => operation.Price)))
                .OrderByDescending(row => row.Revenue)
                .ThenBy(row => row.GroupName)
                .ToList();
        }

        public IReadOnlyList<RevenueReportRow> GetRevenueByMonth(DateTime from, DateTime to) =>
            GetRevenueByPeriod(from, to, date => new DateTime(date.Year, date.Month, 1), "MM.yyyy");

        public IReadOnlyList<RevenueReportRow> GetRevenueByYear(DateTime from, DateTime to) =>
            GetRevenueByPeriod(from, to, date => new DateTime(date.Year, 1, 1), "yyyy");

        private IReadOnlyList<RevenueReportRow> GetRevenueByPeriod(
            DateTime from, DateTime to, Func<DateTime, DateTime> startOfPeriod, string periodFormat)
        {
            var orders = GetRevenueOrders(from, to);

            return _operations
                .GetAll()
                .Where(operation => orders.ContainsKey(operation.OrderId))
                .GroupBy(operation =>
                {
                    var order = orders[operation.OrderId];
                    var date = order.CompletedAt ?? order.AcceptedAt;
                    return startOfPeriod(date);
                })
                .OrderBy(group => group.Key)
                .Select(group => new RevenueReportRow(
                    group.Key.ToString(periodFormat),
                    group.Count(),
                    group.Sum(operation => operation.Price)))
                .ToList();
        }

        public IReadOnlyList<WarehouseOccupancyRow> GetWarehouseOccupancy()
        {
            var activePlaceIds = _history
                .GetAll()
                .Where(record => record.RemovedAt is null)
                .Select(record => record.PlaceId)
                .ToHashSet();

            return _warehouses
                .GetAll()
                .Select(warehouse =>
                {
                    var places = _places.GetByWarehouseId(warehouse.Id).ToList();
                    var occupiedCount = places.Count(place => activePlaceIds.Contains(place.Id));
                    return new WarehouseOccupancyRow(
                        warehouse.Name,
                        warehouse.Capacity,
                        places.Count,
                        occupiedCount,
                        Math.Max(0, warehouse.Capacity - occupiedCount));
                })
                .OrderBy(row => row.WarehouseName)
                .ToList();
        }

        private Dictionary<int, RepairOrder> GetRevenueOrders(DateTime from, DateTime to)
        {
            return _orders
                .GetAll()
                .Where(order => order.Status is OrderStatus.Completed or OrderStatus.Issued)
                .Where(order =>
                {
                    var date = (order.CompletedAt ?? order.AcceptedAt).Date;
                    return date >= from.Date && date <= to.Date;
                })
                .ToDictionary(order => order.Id);
        }
    }
}
