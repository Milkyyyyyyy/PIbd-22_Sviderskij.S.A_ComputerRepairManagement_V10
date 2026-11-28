using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class StoragePlaceListForm : BaseListForm<StoragePlace>
    {
        private readonly IStoragePlaceRepository _places;
        private readonly IFinishedWarehouseRepository _warehouses;
        private readonly IStorageHistoryRepository _history;

        public StoragePlaceListForm(
            IStoragePlaceRepository places,
            IFinishedWarehouseRepository warehouses,
            IStorageHistoryRepository history)
            : base("Места хранения")
        {
            _places = places;
            _warehouses = warehouses;
            _history = history;

            ConfigureColumns();
            EnableAdd(() => ShowForm(null));
            EnableEdit(place => ShowForm(place));
            EnableDelete(DeletePlace);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "placeIdColumn", HeaderText = "Код", FillWeight = 14 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "placeWarehouseIdColumn", HeaderText = "Код склада", FillWeight = 14 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "placeWarehouseNameColumn", HeaderText = "Склад", FillWeight = 36 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "placeNumberColumn", HeaderText = "Номер места", FillWeight = 18 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "placeStatusColumn", HeaderText = "Статус", FillWeight = 18 });
        }

        protected override IEnumerable<StoragePlace> LoadItems() => _places.GetAll();

        protected override void AddRow(StoragePlace item)
        {
            var warehouseName = _warehouses.GetById(item.WarehouseId)?.Name ?? string.Empty;
            var isOccupied = _history.GetActiveByPlaceId(item.Id) is not null;
            ItemsGrid.Rows.Add(
                item.Id,
                item.WarehouseId,
                warehouseName,
                item.PlaceNumber,
                isOccupied ? "Занято" : "Свободно");
        }

        private void ShowForm(StoragePlace? place)
        {
            using var form = new StoragePlaceForm(_places, _warehouses, place);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }

        private void DeletePlace(StoragePlace place)
        {
            if (_history.GetActiveByPlaceId(place.Id) is not null)
            {
                MessageBox.Show(
                    this,
                    "Нельзя удалить занятое место хранения.",
                    "Удаление запрещено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!FormUtils.ConfirmDelete(this, $"место хранения №{place.PlaceNumber}"))
            {
                return;
            }

            _places.Delete(place.Id);
            RefreshItems();
        }
    }
}
