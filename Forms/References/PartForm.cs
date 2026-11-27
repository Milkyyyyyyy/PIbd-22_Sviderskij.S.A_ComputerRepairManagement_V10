using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class PartForm : BaseEditForm
    {
        private readonly IPartRepository _parts;
        private readonly Part? _part;
        private readonly TextBox _nameTextBox = new() { Name = "nameTextBox" };
        private readonly TextBox _unitTextBox = new() { Name = "unitTextBox" };
        private readonly TextBox _descriptionTextBox = new()
        {
            Name = "descriptionTextBox",
            Multiline = true,
            Height = 80,
            ScrollBars = ScrollBars.Vertical
        };

        public PartForm(IPartRepository parts, Part? part)
            : base(part is null ? "Новая запчасть" : "Редактирование запчасти")
        {
            _parts = parts;
            _part = part;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("Название:", _nameTextBox);
            AddField("Единица измерения:", _unitTextBox);
            AddField("Описание:", _descriptionTextBox);

            if (_part is not null)
            {
                _nameTextBox.Text = _part.Name;
                _unitTextBox.Text = _part.Unit;
                _descriptionTextBox.Text = _part.Description;
            }
        }

        protected override bool SaveEntity()
        {
            var name = _nameTextBox.Text.Trim();
            var unit = _unitTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(unit))
            {
                MessageBox.Show(
                    this,
                    "Введите название и единицу измерения запчасти.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var id = _part?.Id ?? FormUtils.GetNextId(_parts.GetAll(), item => item.Id);
            var part = Part.Create(id, name, unit, _descriptionTextBox.Text);

            if (_part is null)
            {
                _parts.Create(part);
            }
            else
            {
                _parts.Update(part);
            }

            return true;
        }
    }
}
