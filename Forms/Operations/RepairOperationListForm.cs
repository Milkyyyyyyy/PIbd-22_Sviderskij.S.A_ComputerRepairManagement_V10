using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.Operations
{
    public class RepairOperationListForm : BaseListForm<RepairOperation>
    {
        private readonly IRepairOperationRepository _operations;
        private readonly IRepairOrderRepository _orders;
        private readonly IRepairTypeRepository _repairTypes;
        private readonly IMasterRepository _masters;

        public RepairOperationListForm(
            IRepairOperationRepository operations,
            IRepairOrderRepository orders,
            IRepairTypeRepository repairTypes,
            IMasterRepository masters)
            : base("Работы по ремонту")
        {
            _operations = operations;
            _orders = orders;
            _repairTypes = repairTypes;
            _masters = masters;

            ConfigureColumns();
            DisableEdit();
            DisableDelete();
            EnableAdd(ShowForm);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "operationIdColumn", HeaderText = "Код", FillWeight = 8 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "operationOrderIdColumn", HeaderText = "Код заявки", FillWeight = 12 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "operationRepairTypeIdColumn", HeaderText = "Код вида ремонта", FillWeight = 15 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "operationMasterIdColumn", HeaderText = "Код мастера", FillWeight = 13 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "operationPerformedAtColumn", HeaderText = "Дата выполнения", FillWeight = 17 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "operationPriceColumn", HeaderText = "Стоимость", FillWeight = 15 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "operationNotesColumn", HeaderText = "Примечание", FillWeight = 20 });
        }

        protected override IEnumerable<RepairOperation> LoadItems() => _operations.GetAll();

        protected override void AddRow(RepairOperation item) =>
            ItemsGrid.Rows.Add(
                item.Id,
                item.OrderId,
                item.RepairTypeId,
                item.MasterId,
                FormUtils.FormatDate(item.PerformedAt),
                item.Price.ToString("0.00"),
                item.Notes ?? string.Empty);

        private void ShowForm()
        {
            using var form = new RepairOperationForm(_operations, _orders, _repairTypes, _masters);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }
    }
}
