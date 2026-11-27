using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class DeviceForm : BaseEditForm
    {
        private readonly IDeviceRepository _devices;
        private readonly IClientRepository _clients;
        private readonly Device? _device;
        private readonly ComboBox _clientComboBox = new()
        {
            Name = "clientComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private readonly TextBox _deviceTypeTextBox = new() { Name = "deviceTypeTextBox" };
        private readonly TextBox _brandTextBox = new() { Name = "brandTextBox" };
        private readonly TextBox _modelTextBox = new() { Name = "modelTextBox" };
        private readonly TextBox _serialNumberTextBox = new() { Name = "serialNumberTextBox" };
        private readonly TextBox _descriptionTextBox = new()
        {
            Name = "descriptionTextBox",
            Multiline = true,
            Height = 80,
            ScrollBars = ScrollBars.Vertical
        };

        public DeviceForm(IDeviceRepository devices, IClientRepository clients, Device? device)
            : base(device is null ? "Новое устройство" : "Редактирование устройства")
        {
            _devices = devices;
            _clients = clients;
            _device = device;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("Клиент:", _clientComboBox);
            AddField("Тип устройства:", _deviceTypeTextBox);
            AddField("Производитель:", _brandTextBox);
            AddField("Модель:", _modelTextBox);
            AddField("Серийный номер:", _serialNumberTextBox);
            AddField("Описание:", _descriptionTextBox);

            _clientComboBox.DataSource = _clients.GetAll().ToList();
            _clientComboBox.DisplayMember = nameof(Client.FullName);
            _clientComboBox.ValueMember = nameof(Client.Id);

            if (_device is null)
            {
                return;
            }

            _clientComboBox.SelectedValue = _device.ClientId;
            _deviceTypeTextBox.Text = _device.DeviceType;
            _brandTextBox.Text = _device.Brand;
            _modelTextBox.Text = _device.Model;
            _serialNumberTextBox.Text = _device.SerialNumber;
            _descriptionTextBox.Text = _device.Description;
        }

        protected override bool SaveEntity()
        {
            if (_clientComboBox.SelectedItem is not Client client)
            {
                MessageBox.Show(
                    this,
                    "Выберите клиента.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var deviceType = _deviceTypeTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(deviceType))
            {
                MessageBox.Show(
                    this,
                    "Введите тип устройства.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var id = _device?.Id ?? FormUtils.GetNextId(_devices.GetAll(), item => item.Id);
            var device = Device.Create(
                id,
                client.Id,
                deviceType,
                _brandTextBox.Text,
                _modelTextBox.Text,
                _serialNumberTextBox.Text,
                _descriptionTextBox.Text);

            if (_device is null)
            {
                _devices.Create(device);
            }
            else
            {
                _devices.Update(device);
            }

            return true;
        }
    }
}
