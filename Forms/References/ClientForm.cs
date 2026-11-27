using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class ClientForm : BaseEditForm
    {
        private readonly IClientRepository _clients;
        private readonly Client? _client;
        private readonly TextBox _fullNameTextBox = new() { Name = "fullNameTextBox" };
        private readonly TextBox _phoneTextBox = new() { Name = "phoneTextBox" };

        public ClientForm(IClientRepository clients, Client? client)
            : base(client is null ? "Новый клиент" : "Редактирование клиента")
        {
            _clients = clients;
            _client = client;

            BuildFields();
        }

        protected override void BuildFields()
        {
            AddField("ФИО:", _fullNameTextBox);
            AddField("Телефон:", _phoneTextBox);

            if (_client is not null)
            {
                _fullNameTextBox.Text = _client.FullName;
                _phoneTextBox.Text = _client.Phone;
            }
        }

        protected override bool SaveEntity()
        {
            var fullName = _fullNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show(
                    this,
                    "Введите ФИО клиента.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            var id = _client?.Id ?? FormUtils.GetNextId(_clients.GetAll(), item => item.Id);
            var client = Client.Create(id, fullName, _phoneTextBox.Text);

            if (_client is null)
            {
                _clients.Create(client);
            }
            else
            {
                _clients.Update(client);
            }

            return true;
        }
    }
}
