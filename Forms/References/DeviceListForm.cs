using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class DeviceListForm : BaseListForm<Device>
    {
        private readonly IDeviceRepository _devices;
        private readonly IClientRepository _clients;

        public DeviceListForm(IDeviceRepository devices, IClientRepository clients)
            : base("Устройства")
        {
            _devices = devices;
            _clients = clients;

            ConfigureColumns();
            EnableAdd(() => ShowForm(null));
            EnableEdit(device => ShowForm(device));
            EnableDelete(DeleteDevice);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "deviceIdColumn", HeaderText = "Код", FillWeight = 8 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "deviceClientIdColumn", HeaderText = "Код клиента", FillWeight = 10 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "deviceTypeColumn", HeaderText = "Тип", FillWeight = 17 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "deviceBrandColumn", HeaderText = "Производитель", FillWeight = 15 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "deviceModelColumn", HeaderText = "Модель", FillWeight = 15 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "deviceSerialNumberColumn", HeaderText = "Серийный номер", FillWeight = 17 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "deviceDescriptionColumn", HeaderText = "Описание", FillWeight = 18 });
        }

        protected override IEnumerable<Device> LoadItems() => _devices.GetAll();

        protected override void AddRow(Device item) =>
            ItemsGrid.Rows.Add(
                item.Id,
                item.ClientId,
                item.DeviceType,
                item.Brand ?? string.Empty,
                item.Model ?? string.Empty,
                item.SerialNumber ?? string.Empty,
                item.Description ?? string.Empty);

        private void ShowForm(Device? device)
        {
            using var form = new DeviceForm(_devices, _clients, device);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }

        private void DeleteDevice(Device device)
        {
            if (!FormUtils.ConfirmDelete(this, $"устройство \"{device.DeviceType}\""))
            {
                return;
            }

            _devices.Delete(device.Id);
            RefreshItems();
        }
    }
}
