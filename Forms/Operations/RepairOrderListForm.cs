using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.Operations
{
    public class RepairOrderListForm : BaseListForm<RepairOrder>
    {
        private readonly IRepairOrderRepository _orders;
        private readonly IDeviceRepository _devices;
        private readonly IStorageHistoryRepository _history;

        public RepairOrderListForm(
            IRepairOrderRepository orders,
            IDeviceRepository devices,
            IStorageHistoryRepository history)
            : base("Заявки на ремонт")
        {
            _orders = orders;
            _devices = devices;
            _history = history;

            ConfigureColumns();
            DisableDelete();
            EnableAdd(() => ShowForm(null));
            EnableEdit(ShowForm);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "orderIdColumn", HeaderText = "Код", FillWeight = 8 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "orderDeviceIdColumn", HeaderText = "Код устройства", FillWeight = 12 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "orderAcceptedAtColumn", HeaderText = "Дата приема", FillWeight = 15 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "orderCompletedAtColumn", HeaderText = "Дата завершения", FillWeight = 15 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "orderStatusColumn", HeaderText = "Статус", FillWeight = 13 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "orderAccessoriesColumn", HeaderText = "Принадлежности", FillWeight = 20 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "orderProblemColumn", HeaderText = "Неисправность", FillWeight = 17 });
        }

        protected override IEnumerable<RepairOrder> LoadItems() => _orders.GetAll();

        protected override void AddRow(RepairOrder item) =>
            ItemsGrid.Rows.Add(
                item.Id,
                item.DeviceId,
                FormUtils.FormatDate(item.AcceptedAt),
                FormUtils.FormatDate(item.CompletedAt),
                FormUtils.GetOrderStatusName(item.Status),
                FormUtils.GetAccessoriesName(item.Accessories),
                item.ProblemDescription ?? string.Empty);

        private void ShowForm(RepairOrder? order)
        {
            using var form = new RepairOrderForm(_orders, _devices, _history, order);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }
    }
}
