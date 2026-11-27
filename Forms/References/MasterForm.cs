using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class MasterForm : BaseEditForm
    {
        private readonly IMasterRepository _masters;
        private readonly Master? _master;
        private readonly TextBox _fullNameTextBox = new() { Name = "fullNameTextBox" };
        private readonly TextBox _phoneTextBox = new() { Name = "phoneTextBox" };

        public MasterForm(IMasterRepository masters, Master? master)
            : base(master is null ? "Новый мастер" : "Редактирование мастера")
        {
            _masters = masters;
            _master = master;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("ФИО:", _fullNameTextBox);
            AddField("Телефон:", _phoneTextBox);

            if (_master is not null)
            {
                _fullNameTextBox.Text = _master.FullName;
                _phoneTextBox.Text = _master.Phone;
            }
        }

        protected override bool SaveEntity()
        {
            var fullName = _fullNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show(
                    this,
                    "Введите ФИО мастера.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var id = _master?.Id ?? FormUtils.GetNextId(_masters.GetAll(), item => item.Id);
            var master = Master.Create(id, fullName, _phoneTextBox.Text);

            if (_master is null)
            {
                _masters.Create(master);
            }
            else
            {
                _masters.Update(master);
            }

            return true;
        }
    }
}
