using ComputerRepairManagement.Reports;

namespace ComputerRepairManagement.Forms.Reports
{
    public class PartsStockReportForm : BaseReportForm
    {
        private readonly ReportService _reports;

        public PartsStockReportForm(ReportService reports)
            : base("Остатки запчастей по складам")
        {
            _reports = reports;

            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "stockWarehouseColumn",
                HeaderText = "Склад",
                FillWeight = 34
            });
            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "stockPartColumn",
                HeaderText = "Запчасть",
                FillWeight = 38
            });
            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "stockUnitColumn",
                HeaderText = "Ед. изм.",
                FillWeight = 12
            });
            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "stockQuantityColumn",
                HeaderText = "Остаток",
                FillWeight = 16
            });
        }

        protected override void BuildReport()
        {
            var rows = _reports.GetStockByWarehouse();

            foreach (var row in rows)
            {
                ReportGrid.Rows.Add(row.WarehouseName, row.PartName, row.Unit, row.Quantity);
            }

            SummaryLabel.Text = $"Позиций: {rows.Count}";
        }
    }
}
