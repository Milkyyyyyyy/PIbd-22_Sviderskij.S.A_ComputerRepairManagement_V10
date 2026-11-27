using ComputerRepairManagement.Reports;

namespace ComputerRepairManagement.Forms.Reports
{
    public class RevenueReportForm : BaseReportForm
    {
        private readonly ReportService _reports;
        private readonly DateTimePicker _fromDatePicker = new()
        {
            Name = "fromDatePicker",
            Format = DateTimePickerFormat.Short,
            Value = new DateTime(DateTime.Today.Year, 1, 1)
        };
        private readonly DateTimePicker _toDatePicker = new()
        {
            Name = "toDatePicker",
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Today
        };
        private readonly ComboBox _groupingComboBox = new()
        {
            Name = "groupingComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 180
        };

        public RevenueReportForm(ReportService reports)
            : base("Выручка за период")
        {
            _reports = reports;

            _groupingComboBox.Items.AddRange(new object[]
            {
                "По видам ремонта",
                "По мастерам",
                "По месяцам",
                "По годам"
            });
            _groupingComboBox.SelectedIndex = 0;

            FilterPanel.Controls.Add(CreateLabel("Период с:"));
            FilterPanel.Controls.Add(_fromDatePicker);
            FilterPanel.Controls.Add(CreateLabel("по:"));
            FilterPanel.Controls.Add(_toDatePicker);
            FilterPanel.Controls.Add(CreateLabel("Группировка:"));
            FilterPanel.Controls.Add(_groupingComboBox);

            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "revenueGroupColumn",
                HeaderText = "Вид ремонта",
                FillWeight = 50
            });
            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "revenueOperationsColumn",
                HeaderText = "Работ",
                FillWeight = 16
            });
            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "revenueAmountColumn",
                HeaderText = "Выручка, руб.",
                FillWeight = 24
            });
        }

        protected override void BuildReport()
        {
            if (_fromDatePicker.Value.Date > _toDatePicker.Value.Date)
            {
                throw new InvalidOperationException(
                    "Начало периода не может быть позже окончания периода.");
            }

            var from = _fromDatePicker.Value.Date;
            var to = _toDatePicker.Value.Date;
            IReadOnlyList<RevenueReportRow> rows;
            string groupHeader;

            switch (_groupingComboBox.SelectedIndex)
            {
                case 1:
                    rows = _reports.GetRevenueByMaster(from, to);
                    groupHeader = "Мастер";
                    break;
                case 2:
                    rows = _reports.GetRevenueByMonth(from, to);
                    groupHeader = "Месяц";
                    break;
                case 3:
                    rows = _reports.GetRevenueByYear(from, to);
                    groupHeader = "Год";
                    break;
                default:
                    rows = _reports.GetRevenueByRepairType(from, to);
                    groupHeader = "Вид ремонта";
                    break;
            }

            ReportGrid.Columns["revenueGroupColumn"]!.HeaderText = groupHeader;

            decimal total = 0;
            var operationsCount = 0;
            foreach (var row in rows)
            {
                total += row.Revenue;
                operationsCount += row.OperationsCount;
                ReportGrid.Rows.Add(
                    row.GroupName,
                    row.OperationsCount,
                    row.Revenue.ToString("N2"));
            }

            SummaryLabel.Text = $"Строк: {rows.Count}; работ: {operationsCount}; итого: {total:N2} руб.";
        }

        private static Label CreateLabel(string text)
        {
            return new Label
            {
                AutoSize = true,
                Text = text,
                Margin = new Padding(8, 8, 0, 0)
            };
        }
    }
}
