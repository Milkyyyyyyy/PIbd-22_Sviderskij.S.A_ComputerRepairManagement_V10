using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.Operations
{
    public class RepairOrderForm : BaseEditForm
    {
        private readonly IRepairOrderRepository _orders;
        private readonly IDeviceRepository _devices;
        private readonly IStorageHistoryRepository _history;
        private readonly RepairOrder? _order;
        private readonly ComboBox _deviceComboBox = new()
        {
            Name = "deviceComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true
        };
        private readonly DateTimePicker _acceptedAtPicker = new()
        {
            Name = "acceptedAtPicker",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm"
        };
        private readonly CheckBox _isCompletedCheckBox = new()
        {
            Name = "isCompletedCheckBox",
            Text = "Ремонт завершен",
            AutoSize = true
        };
        private readonly DateTimePicker _completedAtPicker = new()
        {
            Name = "completedAtPicker",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm",
            Enabled = false
        };
        private readonly ComboBox _statusComboBox = new()
        {
            Name = "statusComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true
        };
        private readonly TextBox _problemDescriptionTextBox = new()
        {
            Name = "problemDescriptionTextBox",
            Multiline = true,
            Height = 80,
            ScrollBars = ScrollBars.Vertical
        };
        private readonly CheckBox _powerCableCheckBox = CreateAccessoryCheckBox("powerCableCheckBox", "Кабель питания");
        private readonly CheckBox _chargerCheckBox = CreateAccessoryCheckBox("chargerCheckBox", "Зарядное устройство");
        private readonly CheckBox _mouseCheckBox = CreateAccessoryCheckBox("mouseCheckBox", "Мышь");
        private readonly CheckBox _keyboardCheckBox = CreateAccessoryCheckBox("keyboardCheckBox", "Клавиатура");
        private readonly CheckBox _carryingCaseCheckBox = CreateAccessoryCheckBox("carryingCaseCheckBox", "Чехол");
        private readonly CheckBox _externalDriveCheckBox = CreateAccessoryCheckBox("externalDriveCheckBox", "Внешний диск");

        public RepairOrderForm(
            IRepairOrderRepository orders,
            IDeviceRepository devices,
            IStorageHistoryRepository history,
            RepairOrder? order = null)
            : base(order is null ? "Новая заявка" : "Редактирование заявки")
        {
            _orders = orders;
            _devices = devices;
            _history = history;
            _order = order;

            BuildFields();
        }

        protected override void BuildFields()
        {
            var accessoriesPanel = new FlowLayoutPanel
            {
                Name = "accessoriesPanel",
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            accessoriesPanel.Controls.Add(_powerCableCheckBox);
            accessoriesPanel.Controls.Add(_chargerCheckBox);
            accessoriesPanel.Controls.Add(_mouseCheckBox);
            accessoriesPanel.Controls.Add(_keyboardCheckBox);
            accessoriesPanel.Controls.Add(_carryingCaseCheckBox);
            accessoriesPanel.Controls.Add(_externalDriveCheckBox);

            AddField("Устройство:", _deviceComboBox);
            AddField("Дата приема:", _acceptedAtPicker);
            AddField("Завершение:", _isCompletedCheckBox);
            AddField("Дата завершения:", _completedAtPicker);
            AddField("Статус:", _statusComboBox);
            AddField("Неисправность:", _problemDescriptionTextBox);
            AddField("Принадлежности:", accessoriesPanel);

            _deviceComboBox.Format += (_, args) =>
            {
                if (args.ListItem is Device device)
                {
                    args.Value = $"{device.Id}: {device.DeviceType} {device.Brand} {device.Model}".Trim();
                }
            };
            _deviceComboBox.DataSource = _devices.GetAll().ToList();

            _statusComboBox.Format += (_, args) =>
            {
                if (args.ListItem is OrderStatus status)
                {
                    args.Value = FormUtils.GetOrderStatusName(status);
                }
            };
            _statusComboBox.DataSource = Enum.GetValues<OrderStatus>();

            _isCompletedCheckBox.CheckedChanged += (_, _) =>
                _completedAtPicker.Enabled = _isCompletedCheckBox.Checked;

            if (_order is not null)
            {
                LoadOrderData();
            }
        }

        private void LoadOrderData()
        {
            _deviceComboBox.SelectedItem = _deviceComboBox.Items
                .Cast<Device>()
                .FirstOrDefault(device => device.Id == _order!.DeviceId);
            _acceptedAtPicker.Value = _order!.AcceptedAt;
            _isCompletedCheckBox.Checked = _order.CompletedAt.HasValue;
            _completedAtPicker.Value = _order.CompletedAt ?? _order.AcceptedAt;
            _statusComboBox.SelectedItem = _order.Status;
            _problemDescriptionTextBox.Text = _order.ProblemDescription;

            _powerCableCheckBox.Checked = _order.Accessories.HasFlag(ReceivedAccessories.PowerCable);
            _chargerCheckBox.Checked = _order.Accessories.HasFlag(ReceivedAccessories.Charger);
            _mouseCheckBox.Checked = _order.Accessories.HasFlag(ReceivedAccessories.Mouse);
            _keyboardCheckBox.Checked = _order.Accessories.HasFlag(ReceivedAccessories.Keyboard);
            _carryingCaseCheckBox.Checked = _order.Accessories.HasFlag(ReceivedAccessories.CarryingCase);
            _externalDriveCheckBox.Checked = _order.Accessories.HasFlag(ReceivedAccessories.ExternalDrive);
        }

        protected override bool SaveEntity()
        {
            if (_deviceComboBox.SelectedItem is not Device device)
            {
                MessageBox.Show(
                    this,
                    "Выберите устройство.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var status = _statusComboBox.SelectedItem is OrderStatus selectedStatus
                ? selectedStatus
                : OrderStatus.New;
            var completedAt = _isCompletedCheckBox.Checked ? _completedAtPicker.Value : (DateTime?)null;
            var accessories = CollectAccessories();

            var id = _order?.Id ?? FormUtils.GetNextId(_orders.GetAll(), item => item.Id);
            var order = RepairOrder.Create(
                id,
                device.Id,
                _acceptedAtPicker.Value,
                completedAt,
                status,
                _problemDescriptionTextBox.Text,
                accessories);

            if (_order is null)
            {
                _orders.Add(order);
            }
            else
            {
                _orders.Update(order);
            }

            if (status == OrderStatus.Issued)
            {
                foreach (var record in _history
                             .GetByOrderId(order.Id)
                             .Where(record => record.RemovedAt is null))
                {
                    _history.Close(record.Id, DateTime.Now);
                }
            }

            return true;
        }

        private ReceivedAccessories CollectAccessories()
        {
            var accessories = ReceivedAccessories.None;
            if (_powerCableCheckBox.Checked)
            {
                accessories |= ReceivedAccessories.PowerCable;
            }

            if (_chargerCheckBox.Checked)
            {
                accessories |= ReceivedAccessories.Charger;
            }

            if (_mouseCheckBox.Checked)
            {
                accessories |= ReceivedAccessories.Mouse;
            }

            if (_keyboardCheckBox.Checked)
            {
                accessories |= ReceivedAccessories.Keyboard;
            }

            if (_carryingCaseCheckBox.Checked)
            {
                accessories |= ReceivedAccessories.CarryingCase;
            }

            if (_externalDriveCheckBox.Checked)
            {
                accessories |= ReceivedAccessories.ExternalDrive;
            }

            return accessories;
        }

        private static CheckBox CreateAccessoryCheckBox(string name, string text)
        {
            return new CheckBox
            {
                Name = name,
                Text = text,
                AutoSize = true
            };
        }
    }
}
