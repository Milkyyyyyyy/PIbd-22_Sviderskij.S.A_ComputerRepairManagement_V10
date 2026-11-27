using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class FinishedWarehouseListForm : BaseListForm<FinishedWarehouse>
    {
        private readonly IFinishedWarehouseRepository _warehouses;
        private readonly IStoragePlaceRepository _places;

        public FinishedWarehouseListForm(
            IFinishedWarehouseRepository warehouses,
            IStoragePlaceRepository places)
            : base("Склады")
        {
            _warehouses = warehouses;
            _places = places;

            ConfigureColumns();
            EnableAdd(() => ShowForm(null));
            EnableEdit(warehouse => ShowForm(warehouse));
            EnableDelete(DeleteWarehouse);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "warehouseIdColumn", HeaderText = "Код", FillWeight = 12 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "warehouseNameColumn", HeaderText = "Название", FillWeight = 34 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "warehouseAddressColumn", HeaderText = "Адрес", FillWeight = 38 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "warehouseCapacityColumn", HeaderText = "Мест", FillWeight = 16 });
        }

        protected override IEnumerable<FinishedWarehouse> LoadItems() => _warehouses.GetAll();

        protected override void AddRow(FinishedWarehouse item) =>
            ItemsGrid.Rows.Add(item.Id, item.Name, item.Address ?? string.Empty, item.Capacity);

        private void ShowForm(FinishedWarehouse? warehouse)
        {
            using var form = new FinishedWarehouseForm(_warehouses, _places, warehouse);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }

        private void DeleteWarehouse(FinishedWarehouse warehouse)
        {
            if (_places.GetByWarehouseId(warehouse.Id).Any())
            {
                MessageBox.Show(
                    this,
                    "Нельзя удалить склад, у которого есть складские места.",
                    "Удаление запрещено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!FormUtils.ConfirmDelete(this, $"склад \"{warehouse.Name}\""))
            {
                return;
            }

            _warehouses.Delete(warehouse.Id);
            RefreshItems();
        }
    }
}
