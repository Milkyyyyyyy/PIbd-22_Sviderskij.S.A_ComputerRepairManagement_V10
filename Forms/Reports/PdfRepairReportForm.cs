using ComputerRepairManagement.Reports.Export;

namespace ComputerRepairManagement.Forms.Reports
{
    public sealed class PdfRepairReportForm : ReportExportForm
    {
        private readonly PdfRepairReport _report;
        private readonly DateTimePicker _date = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };

        public PdfRepairReportForm(PdfRepairReport report)
            : base("Работы по видам ремонта в PDF")
        {
            _report = report;
            BuildFields();
        }

        protected override void BuildFields() => AddField("Дата работ", _date);

        protected override bool SaveEntity()
        {
            var date = _date.Value.Date;
            return SaveReport("Работы по видам ремонта.pdf", "pdf", "Документ PDF", path => _report.Export(path, date));
        }
    }
}
