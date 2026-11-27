using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.Operations
{
    public class StorageHistoryForm : BaseEditForm
    {
        private readonly IStorageHistoryRepository _history;
        private readonly IRepairOrderRepository _orders;
        private readonly IStoragePlaceRepository _places;
        private readonly IFinishedWarehouseRepository _warehouses;
        private readonly StorageHistory? _record;
        private readonly ComboBox _orderComboBox = new()
        {
            Name = "orderComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true
        };
        private readonly ComboBox _placeComboBox = new()
        {
            Name = "placeComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true
        };
        private readonly DateTimePicker _storedAtPicker = new()
        {
            Name = "storedAtPicker",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm"
        };
        private readonly CheckBox _isRemovedCheckBox = new()
        {
            Name = "isRemovedCheckBox",
            Text = "Выдано со склада",
            AutoSize = true
        };
        private readonly DateTimePicker _removedAtPicker = new()
        {
            Name = "removedAtPicker",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm",
            Enabled = false
        };

        public StorageHistoryForm(
            IStorageHistoryRepository history,
            IRepairOrderRepository orders,
            IStoragePlaceRepository places,
            IFinishedWarehouseRepository warehouses,
            StorageHistory? record = null)
            : base(record is null ? "Новая запись истории хранения" : "Редактирование записи хранения")
        {
            _history = history;
            _orders = orders;
            _places = places;
            _warehouses = warehouses;
            _record = record;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("Заявка:", _orderComboBox);
            AddField("Место хранения:", _placeComboBox);
            AddField("Дата размещения:", _storedAtPicker);
            AddField("Выдача:", _isRemovedCheckBox);
            AddField("Дата выдачи:", _removedAtPicker);

            _orderComboBox.Format += (_, args) =>
            {
                if (args.ListItem is RepairOrder order)
                {
                    args.Value = $"№{order.Id} от {order.AcceptedAt:dd.MM.yyyy}";
                }
            };
            _orderComboBox.DataSource = _orders.GetAll().ToList();

            _placeComboBox.Format += (_, args) =>
            {
                if (args.ListItem is StoragePlace place)
                {
                    var warehouseName = _warehouses.GetById(place.WarehouseId)?.Name
                        ?? $"Склад {place.WarehouseId}";
                    args.Value = $"{warehouseName}, место {place.PlaceNumber}";
                }
            };
            _placeComboBox.DataSource = _places
                .GetAll()
                .Where(place => _history.GetActiveByPlaceId(place.Id) is null || place.Id == _record?.PlaceId)
                .ToList();

            _isRemovedCheckBox.CheckedChanged += (_, _) =>
                _removedAtPicker.Enabled = _isRemovedCheckBox.Checked;

            if (_record is not null)
            {
                LoadRecordData();
            }
        }

        private void LoadRecordData()
        {
            _orderComboBox.SelectedItem = _orderComboBox.Items
                .Cast<RepairOrder>()
                .FirstOrDefault(order => order.Id == _record!.OrderId);
            _placeComboBox.SelectedItem = _placeComboBox.Items
                .Cast<StoragePlace>()
                .FirstOrDefault(place => place.Id == _record!.PlaceId);
            _storedAtPicker.Value = _record!.StoredAt;
            _isRemovedCheckBox.Checked = _record.RemovedAt.HasValue;
            _removedAtPicker.Value = _record.RemovedAt ?? _record.StoredAt;
        }

        protected override bool SaveEntity()
        {
            if (_orderComboBox.SelectedItem is not RepairOrder order)
            {
                MessageBox.Show(
                    this,
                    "Выберите заявку.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (_placeComboBox.SelectedItem is not StoragePlace place)
            {
                MessageBox.Show(
                    this,
                    "Выберите место хранения.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var removedAt = _isRemovedCheckBox.Checked ? _removedAtPicker.Value : (DateTime?)null;

            if (removedAt is null)
            {
                var activeAtPlace = _history.GetActiveByPlaceId(place.Id);
                if (activeAtPlace is not null && activeAtPlace.Id != _record?.Id)
                {
                    MessageBox.Show(
                        this,
                        "Это место уже занято другой заявкой.",
                        "Ошибка ввода",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                var activeForOrder = _history
                    .GetByOrderId(order.Id)
                    .FirstOrDefault(record => record.RemovedAt is null && record.Id != _record?.Id);
                if (activeForOrder is not null)
                {
                    MessageBox.Show(
                        this,
                        "У этой заявки уже есть активная запись хранения. Сначала закройте её.",
                        "Ошибка ввода",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }
            }

            var id = _record?.Id ?? FormUtils.GetNextId(_history.GetAll(), item => item.Id);
            var record = StorageHistory.Create(
                id,
                order.Id,
                place.Id,
                _storedAtPicker.Value,
                removedAt);

            if (_record is null)
            {
                _history.Add(record);
            }
            else
            {
                _history.Update(record);
            }

            return true;
        }
    }
}
