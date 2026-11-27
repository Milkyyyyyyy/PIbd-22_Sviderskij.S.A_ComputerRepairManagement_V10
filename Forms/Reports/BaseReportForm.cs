namespace ComputerRepairManagement.Forms.Reports
{
    public abstract class BaseReportForm : Form
    {
        protected DataGridView ReportGrid { get; }
        protected FlowLayoutPanel FilterPanel { get; }
        protected Label SummaryLabel { get; }

        protected BaseReportForm(string title)
        {
            Name = GetType().Name;
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(960, 560);
            MinimumSize = new Size(760, 460);

            ReportGrid = new DataGridView
            {
                Name = "reportGrid",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window,
                BorderStyle = BorderStyle.None,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            FilterPanel = new FlowLayoutPanel
            {
                Name = "filterPanel",
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(8)
            };

            SummaryLabel = new Label
            {
                Name = "summaryLabel",
                AutoSize = true,
                Margin = new Padding(0, 8, 16, 0)
            };

            var refreshButton = new Button
            {
                Name = "refreshReportButton",
                Text = "Обновить",
                AutoSize = true
            };
            refreshButton.Click += (_, _) => RefreshReport();

            var closeButton = new Button
            {
                Name = "closeButton",
                Text = "Закрыть",
                AutoSize = true
            };
            closeButton.Click += (_, _) => Close();

            var bottomPanel = new FlowLayoutPanel
            {
                Name = "bottomPanel",
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(8),
                Height = 48
            };
            bottomPanel.Controls.Add(SummaryLabel);
            bottomPanel.Controls.Add(refreshButton);
            bottomPanel.Controls.Add(closeButton);

            Controls.Add(ReportGrid);
            Controls.Add(FilterPanel);
            Controls.Add(bottomPanel);

            Load += (_, _) => RefreshReport();
        }

        protected abstract void BuildReport();

        protected void RefreshReport()
        {
            try
            {
                ReportGrid.Rows.Clear();
                BuildReport();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Ошибка построения отчета",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
