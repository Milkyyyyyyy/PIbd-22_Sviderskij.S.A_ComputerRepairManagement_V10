using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class RepairTypeListForm : BaseListForm<RepairType>
    {
        private readonly IRepairTypeRepository _repairTypes;

        public RepairTypeListForm(IRepairTypeRepository repairTypes)
            : base("Виды ремонта")
        {
            _repairTypes = repairTypes;

            ConfigureColumns();
            EnableAdd(() => ShowForm(null));
            EnableEdit(repairType => ShowForm(repairType));
            EnableDelete(DeleteRepairType);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "repairTypeIdColumn", HeaderText = "Код", FillWeight = 15 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "repairTypeNameColumn", HeaderText = "Название", FillWeight = 40 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "repairTypeDescriptionColumn", HeaderText = "Описание", FillWeight = 45 });
        }

        protected override IEnumerable<RepairType> LoadItems() => _repairTypes.GetAll();

        protected override void AddRow(RepairType item) =>
            ItemsGrid.Rows.Add(item.Id, item.Name, item.Description ?? string.Empty);

        private void ShowForm(RepairType? repairType)
        {
            using var form = new RepairTypeForm(_repairTypes, repairType);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }

        private void DeleteRepairType(RepairType repairType)
        {
            if (!FormUtils.ConfirmDelete(this, $"вид ремонта \"{repairType.Name}\""))
            {
                return;
            }

            _repairTypes.Delete(repairType.Id);
            RefreshItems();
        }
    }
}
