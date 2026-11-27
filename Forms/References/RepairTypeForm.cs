using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class RepairTypeForm : BaseEditForm
    {
        private readonly IRepairTypeRepository _repairTypes;
        private readonly RepairType? _repairType;
        private readonly TextBox _nameTextBox = new() { Name = "nameTextBox" };
        private readonly TextBox _descriptionTextBox = new()
        {
            Name = "descriptionTextBox",
            Multiline = true,
            Height = 80,
            ScrollBars = ScrollBars.Vertical
        };

        public RepairTypeForm(IRepairTypeRepository repairTypes, RepairType? repairType)
            : base(repairType is null ? "Новый вид ремонта" : "Редактирование вида ремонта")
        {
            _repairTypes = repairTypes;
            _repairType = repairType;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("Название:", _nameTextBox);
            AddField("Описание:", _descriptionTextBox);

            if (_repairType is not null)
            {
                _nameTextBox.Text = _repairType.Name;
                _descriptionTextBox.Text = _repairType.Description;
            }
        }

        protected override bool SaveEntity()
        {
            var name = _nameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    this,
                    "Введите название вида ремонта.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var id = _repairType?.Id ?? FormUtils.GetNextId(_repairTypes.GetAll(), item => item.Id);
            var repairType = RepairType.Create(id, name, _descriptionTextBox.Text);

            if (_repairType is null)
            {
                _repairTypes.Create(repairType);
            }
            else
            {
                _repairTypes.Update(repairType);
            }

            return true;
        }
    }
}
