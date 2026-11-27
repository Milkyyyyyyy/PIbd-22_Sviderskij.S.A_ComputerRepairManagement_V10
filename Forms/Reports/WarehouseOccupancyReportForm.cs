using ComputerRepairManagement.Reports;

namespace ComputerRepairManagement.Forms.Reports
{
    public class WarehouseOccupancyReportForm : BaseReportForm
    {
        private readonly ReportService _reports;

        public WarehouseOccupancyReportForm(ReportService reports)
            : base("Занятость складов")
        {
            _reports = reports;

            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "occupancyWarehouseColumn",
                HeaderText = "Склад",
                FillWeight = 40
            });
            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "occupancyCapacityColumn",
                HeaderText = "Вместимость",
                FillWeight = 15
            });
            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "occupancyPlacesColumn",
                HeaderText = "Мест создано",
                FillWeight = 15
            });
            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "occupancyOccupiedColumn",
                HeaderText = "Занято",
                FillWeight = 15
            });
            ReportGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "occupancyFreeColumn",
                HeaderText = "Свободно",
                FillWeight = 15
            });
        }

        protected override void BuildReport()
        {
            var rows = _reports.GetWarehouseOccupancy();

            var capacity = 0;
            var occupied = 0;
            foreach (var row in rows)
            {
                capacity += row.Capacity;
                occupied += row.OccupiedCount;
                ReportGrid.Rows.Add(
                    row.WarehouseName,
                    row.Capacity,
                    row.PlacesCount,
                    row.OccupiedCount,
                    row.FreeCount);
            }

            SummaryLabel.Text =
                $"Складов: {rows.Count}; мест: {capacity}; занято: {occupied}; свободно: {capacity - occupied}";
        }
    }
}
