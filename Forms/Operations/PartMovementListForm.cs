using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.Operations
{
    public class PartMovementListForm : BaseListForm<PartMovement>
    {
        private readonly IPartMovementRepository _movements;
        private readonly IPartRepository _parts;
        private readonly IRepairOperationRepository _operations;
        private readonly IFinishedWarehouseRepository _warehouses;

        public PartMovementListForm(
            IPartMovementRepository movements,
            IPartRepository parts,
            IRepairOperationRepository operations,
            IFinishedWarehouseRepository warehouses)
            : base("Движения запчастей")
        {
            _movements = movements;
            _parts = parts;
            _operations = operations;
            _warehouses = warehouses;

            ConfigureColumns();
            DisableEdit();
            DisableDelete();
            EnableAdd(ShowForm);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "movementIdColumn", HeaderText = "Код", FillWeight = 8 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "movementPartIdColumn", HeaderText = "Код запчасти", FillWeight = 12 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "movementWarehouseNameColumn", HeaderText = "Склад", FillWeight = 20 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "movementOperationIdColumn", HeaderText = "Код работы", FillWeight = 12 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "movementTypeColumn", HeaderText = "Тип", FillWeight = 12 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "movementQuantityColumn", HeaderText = "Количество", FillWeight = 12 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "movementDateColumn", HeaderText = "Дата", FillWeight = 24 });
        }

        protected override IEnumerable<PartMovement> LoadItems() => _movements.GetAll();

        protected override void AddRow(PartMovement item)
        {
            var warehouseName = _warehouses.GetById(item.WarehouseId)?.Name ?? string.Empty;
            ItemsGrid.Rows.Add(
                item.Id,
                item.PartId,
                warehouseName,
                item.OperationId?.ToString() ?? string.Empty,
                FormUtils.GetMovementTypeName(item.MovementType),
                item.Quantity,
                FormUtils.FormatDate(item.MovementDate));
        }

        private void ShowForm()
        {
            using var form = new PartMovementForm(_movements, _parts, _operations, _warehouses);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }
    }
}
