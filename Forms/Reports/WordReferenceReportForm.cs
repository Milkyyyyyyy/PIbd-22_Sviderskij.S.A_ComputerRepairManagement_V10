using ComputerRepairManagement.Reports.Export;

namespace ComputerRepairManagement.Forms.Reports
{
    public sealed class WordReferenceReportForm : ReportExportForm
    {
        private readonly WordReferenceReport _report;
        private readonly List<CheckBox> _catalogs = [];

        public WordReferenceReportForm(WordReferenceReport report)
            : base("Справочники в Word")
        {
            _report = report;
            BuildFields();
        }

        protected override void BuildFields()
        {
            var choices = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true
            };

            foreach (var name in _report.CatalogNames)
            {
                var choice = new CheckBox { Text = name, Checked = true, AutoSize = true };
                _catalogs.Add(choice);
                choices.Controls.Add(choice);
            }

            AddField("Справочники", choices);
        }

        protected override bool SaveEntity()
        {
            var selected = _catalogs.Where(choice => choice.Checked).Select(choice => choice.Text).ToArray();
            if (selected.Length == 0)
            {
                throw new InvalidOperationException("Отметьте хотя бы один справочник.");
            }

            return SaveReport("Справочники.docx", "docx", "Документ Word", path => _report.Export(path, selected));
        }
    }
}
