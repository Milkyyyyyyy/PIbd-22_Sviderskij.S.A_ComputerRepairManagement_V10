using ComputerRepairManagement.Reports.Documents;
using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Reports.Export
{
    public sealed class ExcelWarehouseReport(
        ReportOutput output,
        IFinishedWarehouseRepository warehouses,
        IPartMovementRepository movements,
        IPartRepository parts,
        IStoragePlaceRepository places,
        IStorageHistoryRepository storage)
    {
        public IReadOnlyList<FinishedWarehouse> GetWarehouses() => warehouses.GetAll().ToArray();

        public void Export(string path, int warehouseId, DateTime from, DateTime to)
        {
            output.Save(path, "Операции склада Excel", new { warehouseId, from = from.Date, to = to.Date }, stream =>
            {
                if (from.Date > to.Date)
                {
                    throw new ArgumentException("Начало периода не может быть позже окончания.");
                }

                var warehouse = warehouses.GetById(warehouseId)
                    ?? throw new InvalidOperationException("Выбранный склад не найден.");
                var rows = ReadRows(warehouseId, from.Date, to.Date);
                var sheet = new ExcelBuilder();
                sheet.AddTitle($"Операции склада «{warehouse.Name}»");
                sheet.AddText($"Период с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}");
                if (rows.Length == 0)
                {
                    sheet.AddText("За выбранный период операций нет.");
                }

                sheet.AddTable(
                    ["Дата", "Операция", "Комплектующая", "Ед. изм.", "Приход", "Расход", "Заявка", "Место", "Принято", "Снято"],
                    [22, 25, 32, 14, 13, 13, 13, 13, 13, 13],
                    rows.Select(row => (IReadOnlyList<object?>)
                        new object?[] { row.Date, row.Operation, row.Part, row.Unit, row.Incoming, row.Outgoing,
                            row.OrderId, row.PlaceNumber, row.Stored, row.Removed }),
                    ["Итого", $"Операций: {rows.Length}", null, null,
                        TotalParts(rows, row => row.Incoming), TotalParts(rows, row => row.Outgoing),
                        null, null, rows.Sum(row => row.Stored), rows.Sum(row => row.Removed)]);
                sheet.Save(stream, "Операции склада");
            });
        }

        private WarehouseRow[] ReadRows(int warehouseId, DateTime from, DateTime to)
        {
            bool InPeriod(DateTime date) => date.Date >= from && date.Date <= to;

            var partNames = parts.GetAll().ToDictionary(part => part.Id);
            var warehousePlaces = places.GetByWarehouseId(warehouseId).ToDictionary(place => place.Id);
            var partRows = movements.GetByWarehouseId(warehouseId)
                .Where(movement => InPeriod(movement.MovementDate))
                .Select(movement =>
                {
                    var part = partNames.GetValueOrDefault(movement.PartId);
                    var incoming = movement.MovementType == MovementType.Incoming;
                    return new WarehouseRow(movement.MovementDate, incoming ? "Приход деталей" : "Расход деталей",
                        Part: part?.Name ?? $"Деталь №{movement.PartId}", Unit: part?.Unit,
                        Incoming: incoming ? movement.Quantity : null, Outgoing: incoming ? null : movement.Quantity);
                });

            var history = storage.GetAll().Where(record => warehousePlaces.ContainsKey(record.PlaceId)).ToArray();
            var stored = history.Where(record => InPeriod(record.StoredAt))
                .Select(record => new WarehouseRow(record.StoredAt, "Размещение техники", OrderId: record.OrderId,
                    PlaceNumber: warehousePlaces[record.PlaceId].PlaceNumber, Stored: 1));
            var removed = history.Where(record => record.RemovedAt.HasValue && InPeriod(record.RemovedAt.Value))
                .Select(record => new WarehouseRow(record.RemovedAt!.Value, "Снятие с хранения", OrderId: record.OrderId,
                    PlaceNumber: warehousePlaces[record.PlaceId].PlaceNumber, Removed: 1));

            return partRows.Concat(stored).Concat(removed).OrderBy(row => row.Date).ToArray();
        }

        private static object TotalParts(IEnumerable<WarehouseRow> rows, Func<WarehouseRow, int?> quantity)
        {
            var totals = rows.Where(row => quantity(row).HasValue)
                .GroupBy(row => row.Unit)
                .Select(group => new { Unit = group.Key, Count = group.Sum(row => (long)quantity(row)!.Value) })
                .OrderBy(total => total.Unit)
                .ToArray();

            return totals.Length switch
            {
                0 => 0L,
                1 => totals[0].Count,
                _ => string.Join("\n", totals.Select(total => $"{total.Count} {total.Unit}"))
            };
        }

        private sealed record WarehouseRow(
            DateTime Date, string Operation, string? Part = null, string? Unit = null,
            int? Incoming = null, int? Outgoing = null, int? OrderId = null, int? PlaceNumber = null,
            int? Stored = null, int? Removed = null);
    }
}
