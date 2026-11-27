using ComputerRepairManagement.Reports.Export;

namespace ComputerRepairManagement.Forms.Reports
{
    public sealed class ExcelWarehouseReportForm : ReportExportForm
    {
        private readonly ExcelWarehouseReport _report;
        private readonly ComboBox _warehouse = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DateTimePicker _from = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
        private readonly DateTimePicker _to = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };

        public ExcelWarehouseReportForm(ExcelWarehouseReport report)
            : base("Операции склада в Excel")
        {
            _report = report;
            BuildFields();
        }

        protected override void BuildFields()
        {
            _warehouse.DisplayMember = nameof(FinishedWarehouse.Name);
            _warehouse.DataSource = _report.GetWarehouses().ToList();
            AddField("Склад", _warehouse);
            AddField("С даты", _from);
            AddField("По дату", _to);
        }

        protected override bool SaveEntity()
        {
            if (_warehouse.SelectedItem is not FinishedWarehouse warehouse)
            {
                throw new InvalidOperationException("Выберите склад. Склады можно добавить в справочниках.");
            }

            var from = _from.Value.Date;
            var to = _to.Value.Date;
            if (from > to)
            {
                throw new InvalidOperationException("Начало периода не может быть позже окончания.");
            }

            return SaveReport("Операции склада.xlsx", "xlsx", "Книга Excel",
                path => _report.Export(path, warehouse.Id, from, to));
        }
    }
}
