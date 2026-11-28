using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.Operations
{
    public class StorageHistoryListForm : BaseListForm<StorageHistory>
    {
        private readonly IStorageHistoryRepository _history;
        private readonly IRepairOrderRepository _orders;
        private readonly IStoragePlaceRepository _places;
        private readonly IFinishedWarehouseRepository _warehouses;

        public StorageHistoryListForm(
            IStorageHistoryRepository history,
            IRepairOrderRepository orders,
            IStoragePlaceRepository places,
            IFinishedWarehouseRepository warehouses)
            : base("История хранения")
        {
            _history = history;
            _orders = orders;
            _places = places;
            _warehouses = warehouses;

            ConfigureColumns();
            DisableDelete();
            EnableAdd(() => ShowForm(null));
            EnableEdit(ShowForm);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "historyIdColumn", HeaderText = "Код", FillWeight = 8 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "historyOrderColumn", HeaderText = "Заявка", FillWeight = 14 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "historyWarehouseColumn", HeaderText = "Склад", FillWeight = 24 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "historyPlaceColumn", HeaderText = "Место", FillWeight = 10 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "historyStoredAtColumn", HeaderText = "Дата размещения", FillWeight = 22 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "historyRemovedAtColumn", HeaderText = "Дата выдачи", FillWeight = 22 });
        }

        protected override IEnumerable<StorageHistory> LoadItems() => _history.GetAll();

        protected override void AddRow(StorageHistory item)
        {
            var place = _places.GetById(item.PlaceId);
            var warehouseName = place is null
                ? string.Empty
                : _warehouses.GetById(place.WarehouseId)?.Name ?? string.Empty;

            ItemsGrid.Rows.Add(
                item.Id,
                $"№{item.OrderId}",
                warehouseName,
                place?.PlaceNumber.ToString() ?? string.Empty,
                FormUtils.FormatDate(item.StoredAt),
                FormUtils.FormatDate(item.RemovedAt));
        }

        private void ShowForm(StorageHistory? record)
        {
            using var form = new StorageHistoryForm(_history, _orders, _places, _warehouses, record);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }
    }
}
