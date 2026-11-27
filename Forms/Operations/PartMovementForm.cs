using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.Operations
{
    public class PartMovementForm : BaseEditForm
    {
        private readonly IPartMovementRepository _movements;
        private readonly IPartRepository _parts;
        private readonly IRepairOperationRepository _operations;
        private readonly IFinishedWarehouseRepository _warehouses;
        private readonly ComboBox _partComboBox = new()
        {
            Name = "partComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private readonly ComboBox _warehouseComboBox = new()
        {
            Name = "warehouseComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private readonly CheckBox _isOperationLinkedCheckBox = new()
        {
            Name = "isOperationLinkedCheckBox",
            Text = "Связано с работой",
            AutoSize = true
        };
        private readonly ComboBox _operationComboBox = new()
        {
            Name = "operationComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true,
            Enabled = false
        };
        private readonly ComboBox _movementTypeComboBox = new()
        {
            Name = "movementTypeComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true
        };
        private readonly NumericUpDown _quantityNumeric = new()
        {
            Name = "quantityNumeric",
            Minimum = 1,
            Maximum = 100000,
            Value = 1
        };
        private readonly DateTimePicker _movementDatePicker = new()
        {
            Name = "movementDatePicker",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm"
        };

        public PartMovementForm(
            IPartMovementRepository movements,
            IPartRepository parts,
            IRepairOperationRepository operations,
            IFinishedWarehouseRepository warehouses)
            : base("Новое движение запчасти")
        {
            _movements = movements;
            _parts = parts;
            _operations = operations;
            _warehouses = warehouses;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("Запчасть:", _partComboBox);
            AddField("Склад:", _warehouseComboBox);
            AddField("Связь с работой:", _isOperationLinkedCheckBox);
            AddField("Работа:", _operationComboBox);
            AddField("Тип движения:", _movementTypeComboBox);
            AddField("Количество:", _quantityNumeric);
            AddField("Дата движения:", _movementDatePicker);

            _partComboBox.DataSource = _parts.GetAll().ToList();
            _partComboBox.DisplayMember = nameof(Part.Name);

            _warehouseComboBox.DataSource = _warehouses.GetAll().ToList();
            _warehouseComboBox.DisplayMember = nameof(FinishedWarehouse.Name);

            _operationComboBox.Format += (_, args) =>
            {
                if (args.ListItem is RepairOperation operation)
                {
                    args.Value = $"№{operation.Id} (заявка №{operation.OrderId})";
                }
            };
            _operationComboBox.DataSource = _operations.GetAll().ToList();

            _movementTypeComboBox.Format += (_, args) =>
            {
                if (args.ListItem is MovementType movementType)
                {
                    args.Value = FormUtils.GetMovementTypeName(movementType);
                }
            };
            _movementTypeComboBox.DataSource = Enum.GetValues<MovementType>();

            _isOperationLinkedCheckBox.CheckedChanged += (_, _) =>
                _operationComboBox.Enabled = _isOperationLinkedCheckBox.Checked;
        }

        protected override bool SaveEntity()
        {
            if (_partComboBox.SelectedItem is not Part part)
            {
                MessageBox.Show(
                    this,
                    "Выберите запчасть.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (_warehouseComboBox.SelectedItem is not FinishedWarehouse warehouse)
            {
                MessageBox.Show(
                    this,
                    "Выберите склад.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            int? operationId = null;
            if (_isOperationLinkedCheckBox.Checked)
            {
                if (_operationComboBox.SelectedItem is not RepairOperation operation)
                {
                    MessageBox.Show(
                        this,
                        "Выберите работу или отключите связь с работой.",
                        "Ошибка ввода",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                operationId = operation.Id;
            }

            var movementType = _movementTypeComboBox.SelectedItem is MovementType selectedType
                ? selectedType
                : MovementType.Incoming;
            var quantity = (int)_quantityNumeric.Value;

            if (movementType == MovementType.Outgoing)
            {
                var stock = GetStock(part.Id, warehouse.Id);
                if (quantity > stock)
                {
                    MessageBox.Show(
                        this,
                        $"Недостаточно запчастей на складе. Доступный остаток: {stock}.",
                        "Ошибка ввода",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }
            }

            var id = FormUtils.GetNextId(_movements.GetAll(), item => item.Id);
            var movement = PartMovement.Create(
                id,
                part.Id,
                warehouse.Id,
                operationId,
                movementType,
                quantity,
                _movementDatePicker.Value);

            _movements.Add(movement);
            return true;
        }

        private int GetStock(int partId, int warehouseId)
        {
            return _movements
                .GetByPartId(partId)
                .Where(movement => movement.WarehouseId == warehouseId)
                .Sum(movement => movement.MovementType == MovementType.Incoming
                    ? movement.Quantity
                    : -movement.Quantity);
        }
    }
}
