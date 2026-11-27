using ComputerRepairManagement.Reports.Documents;
using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Reports.Export
{
    public sealed class WordReferenceReport
    {
        private readonly ReportOutput _output;
        private readonly Catalog[] _catalogs;

        public WordReferenceReport(
            ReportOutput output, IClientRepository clients, IDeviceRepository devices,
            IMasterRepository masters, IRepairTypeRepository repairTypes, IPartRepository parts,
            IFinishedWarehouseRepository warehouses, IStoragePlaceRepository places)
        {
            _output = output;
            _catalogs =
            [
                new("Клиенты", [1100, 8700, 4200], ["Код", "Имя", "Телефон"],
                    () => clients.GetAll().Select(client =>
                        Row(client.Id, client.FullName, client.Phone))),
                new("Устройства", [900, 1200, 2000, 1700, 1700, 2500, 4000],
                    ["Код", "Код клиента", "Тип", "Марка", "Модель", "Серийный номер", "Описание"],
                    () => devices.GetAll().Select(device =>
                        Row(device.Id, device.ClientId, device.DeviceType, device.Brand, device.Model,
                            device.SerialNumber, device.Description))),
                new("Мастера", [1100, 8700, 4200], ["Код", "Имя", "Телефон"],
                    () => masters.GetAll().Select(master =>
                        Row(master.Id, master.FullName, master.Phone))),
                new("Виды ремонта", [1100, 4700, 8200], ["Код", "Название", "Описание"],
                    () => repairTypes.GetAll().Select(type =>
                        Row(type.Id, type.Name, type.Description))),
                new("Запчасти", [1100, 4600, 2100, 6200], ["Код", "Название", "Ед. изм.", "Описание"],
                    () => parts.GetAll().Select(part =>
                        Row(part.Id, part.Name, part.Unit, part.Description))),
                new("Склады", [1100, 4500, 6400, 2000], ["Код", "Название", "Адрес", "Мест"],
                    () => warehouses.GetAll().Select(warehouse =>
                        Row(warehouse.Id, warehouse.Name, warehouse.Address, warehouse.Capacity))),
                new("Места хранения", [2400, 4800, 6800], ["Код", "Код склада", "Номер места"],
                    () => places.GetAll().Select(place =>
                        Row(place.Id, place.WarehouseId, place.PlaceNumber)))
            ];
        }

        public IReadOnlyList<string> CatalogNames => _catalogs.Select(catalog => catalog.Name).ToArray();

        public void Export(string path, IReadOnlyCollection<string> selectedNames)
        {
            _output.Save(path, "Справочники Word", new { Справочники = selectedNames }, stream =>
            {
                var catalogs = _catalogs.Where(catalog => selectedNames.Contains(catalog.Name)).ToList();
                if (catalogs.Count == 0 || catalogs.Count != selectedNames.Count)
                {
                    throw new ArgumentException("Выберите справочники для выгрузки.");
                }

                var document = new WordBuilder();
                document.AddTitle("Справочники сервисного центра");
                document.AddText($"Дата формирования {DateTime.Today:dd.MM.yyyy}");
                foreach (var catalog in catalogs)
                {
                    var rows = catalog.ReadRows().ToArray();
                    document.AddTitle(catalog.Name);
                    var visibleRows = rows.Length == 0
                        ? new[] { catalog.Headers.Select((_, index) => index == 0 ? "Нет записей" : "").ToArray() }
                        : rows;
                    document.AddTable(catalog.Widths, catalog.Headers, visibleRows);
                }

                document.Save(stream);
            });
        }

        private static string[] Row(params object?[] values) =>
            values.Select(value => value?.ToString() ?? string.Empty).ToArray();

        private sealed record Catalog(string Name, int[] Widths, string[] Headers, Func<IEnumerable<string[]>> ReadRows);
    }
}
