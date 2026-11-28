using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class ClientListForm : BaseListForm<Client>
    {
        private readonly IClientRepository _clients;

        public ClientListForm(IClientRepository clients)
            : base("Клиенты")
        {
            _clients = clients;

            ConfigureColumns();
            EnableAdd(() => ShowForm(null));
            EnableEdit(client => ShowForm(client));
            EnableDelete(DeleteClient);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "clientIdColumn", HeaderText = "Код", FillWeight = 15 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "clientFullNameColumn", HeaderText = "ФИО", FillWeight = 55 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "clientPhoneColumn", HeaderText = "Телефон", FillWeight = 30 });
        }

        protected override IEnumerable<Client> LoadItems() => _clients.GetAll();

        protected override void AddRow(Client item) =>
            ItemsGrid.Rows.Add(item.Id, item.FullName, item.Phone ?? string.Empty);

        private void ShowForm(Client? client)
        {
            using var form = new ClientForm(_clients, client);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }

        private void DeleteClient(Client client)
        {
            if (!FormUtils.ConfirmDelete(this, $"клиента \"{client.FullName}\""))
            {
                return;
            }

            _clients.Delete(client.Id);
            RefreshItems();
        }
    }
}
