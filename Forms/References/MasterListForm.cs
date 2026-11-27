using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class MasterListForm : BaseListForm<Master>
    {
        private readonly IMasterRepository _masters;

        public MasterListForm(IMasterRepository masters)
            : base("Мастера")
        {
            _masters = masters;

            ConfigureColumns();
            EnableAdd(() => ShowForm(null));
            EnableEdit(master => ShowForm(master));
            EnableDelete(DeleteMaster);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "masterIdColumn", HeaderText = "Код", FillWeight = 15 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "masterFullNameColumn", HeaderText = "ФИО", FillWeight = 55 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "masterPhoneColumn", HeaderText = "Телефон", FillWeight = 30 });
        }

        protected override IEnumerable<Master> LoadItems() => _masters.GetAll();

        protected override void AddRow(Master item) =>
            ItemsGrid.Rows.Add(item.Id, item.FullName, item.Phone ?? string.Empty);

        private void ShowForm(Master? master)
        {
            using var form = new MasterForm(_masters, master);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }

        private void DeleteMaster(Master master)
        {
            if (!FormUtils.ConfirmDelete(this, $"мастера \"{master.FullName}\""))
            {
                return;
            }

            _masters.Delete(master.Id);
            RefreshItems();
        }
    }
}
