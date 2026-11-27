namespace ComputerRepairManagement.Forms
{
    public abstract class BaseEditForm : Form
    {
        protected TableLayoutPanel FieldsPanel { get; }

        protected BaseEditForm(string title)
        {
            Name = GetType().Name;
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(12);

            FieldsPanel = new TableLayoutPanel
            {
                Name = "fieldsPanel",
                ColumnCount = 2,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Fill
            };
            FieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            FieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));

            var saveButton = new Button { Name = "saveButton", Text = "Сохранить", AutoSize = true };
            var cancelButton = new Button { Name = "cancelButton", Text = "Отмена", AutoSize = true };

            saveButton.Click += SaveButton_Click;
            cancelButton.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            var buttonsPanel = new FlowLayoutPanel
            {
                Name = "buttonsPanel",
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0)
            };
            buttonsPanel.Controls.Add(saveButton);
            buttonsPanel.Controls.Add(cancelButton);

            Controls.Add(FieldsPanel);
            Controls.Add(buttonsPanel);

            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }

        protected abstract void BuildFields();

        protected abstract bool SaveEntity();

        protected void AddField(string labelText, Control control)
        {
            var row = FieldsPanel.RowCount++;
            FieldsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var label = new Label
            {
                Name = $"{control.Name}Label",
                Text = labelText,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(3, 8, 12, 3)
            };
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(3, 5, 3, 5);

            FieldsPanel.Controls.Add(label, 0, row);
            FieldsPanel.Controls.Add(control, 1, row);
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!SaveEntity())
                {
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Ошибка сохранения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
