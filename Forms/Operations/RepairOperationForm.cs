using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.Operations
{
    public class RepairOperationForm : BaseEditForm
    {
        private readonly IRepairOperationRepository _operations;
        private readonly IRepairOrderRepository _orders;
        private readonly IRepairTypeRepository _repairTypes;
        private readonly IMasterRepository _masters;
        private readonly ComboBox _orderComboBox = new()
        {
            Name = "orderComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true
        };
        private readonly ComboBox _repairTypeComboBox = new()
        {
            Name = "repairTypeComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private readonly ComboBox _masterComboBox = new()
        {
            Name = "masterComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private readonly DateTimePicker _performedAtPicker = new()
        {
            Name = "performedAtPicker",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm"
        };
        private readonly NumericUpDown _priceNumeric = new()
        {
            Name = "priceNumeric",
            DecimalPlaces = 2,
            Maximum = 1000000,
            Minimum = 0
        };
        private readonly TextBox _notesTextBox = new()
        {
            Name = "notesTextBox",
            Multiline = true,
            Height = 80,
            ScrollBars = ScrollBars.Vertical
        };

        public RepairOperationForm(
            IRepairOperationRepository operations,
            IRepairOrderRepository orders,
            IRepairTypeRepository repairTypes,
            IMasterRepository masters)
            : base("Новая работа по ремонту")
        {
            _operations = operations;
            _orders = orders;
            _repairTypes = repairTypes;
            _masters = masters;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("Заявка:", _orderComboBox);
            AddField("Вид ремонта:", _repairTypeComboBox);
            AddField("Мастер:", _masterComboBox);
            AddField("Дата выполнения:", _performedAtPicker);
            AddField("Стоимость:", _priceNumeric);
            AddField("Примечание:", _notesTextBox);

            _orderComboBox.Format += (_, args) =>
            {
                if (args.ListItem is RepairOrder order)
                {
                    args.Value = $"№{order.Id} от {order.AcceptedAt:dd.MM.yyyy}";
                }
            };
            _orderComboBox.DataSource = _orders.GetAll().ToList();

            _repairTypeComboBox.DataSource = _repairTypes.GetAll().ToList();
            _repairTypeComboBox.DisplayMember = nameof(RepairType.Name);

            _masterComboBox.DataSource = _masters.GetAll().ToList();
            _masterComboBox.DisplayMember = nameof(Master.FullName);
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

            if (_repairTypeComboBox.SelectedItem is not RepairType repairType)
            {
                MessageBox.Show(
                    this,
                    "Выберите вид ремонта.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (_masterComboBox.SelectedItem is not Master master)
            {
                MessageBox.Show(
                    this,
                    "Выберите мастера.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var id = FormUtils.GetNextId(_operations.GetAll(), item => item.Id);
            var operation = RepairOperation.Create(
                id,
                order.Id,
                repairType.Id,
                master.Id,
                _performedAtPicker.Value,
                _priceNumeric.Value,
                _notesTextBox.Text);

            _operations.Add(operation);
            return true;
        }
    }
}
