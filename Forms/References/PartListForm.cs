using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Forms.References
{
    public class PartListForm : BaseListForm<Part>
    {
        private readonly IPartRepository _parts;

        public PartListForm(IPartRepository parts)
            : base("Запчасти")
        {
            _parts = parts;

            ConfigureColumns();
            EnableAdd(() => ShowForm(null));
            EnableEdit(part => ShowForm(part));
            EnableDelete(DeletePart);
        }

        private void ConfigureColumns()
        {
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "partIdColumn", HeaderText = "Код", FillWeight = 12 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "partNameColumn", HeaderText = "Название", FillWeight = 36 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "partUnitColumn", HeaderText = "Ед. изм.", FillWeight = 17 });
            ItemsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "partDescriptionColumn", HeaderText = "Описание", FillWeight = 35 });
        }

        protected override IEnumerable<Part> LoadItems() => _parts.GetAll();

        protected override void AddRow(Part item) =>
            ItemsGrid.Rows.Add(item.Id, item.Name, item.Unit, item.Description ?? string.Empty);

        private void ShowForm(Part? part)
        {
            using var form = new PartForm(_parts, part);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshItems();
            }
        }

        private void DeletePart(Part part)
        {
            if (!FormUtils.ConfirmDelete(this, $"запчасть \"{part.Name}\""))
            {
                return;
            }

            _parts.Delete(part.Id);
            RefreshItems();
        }
    }
}
