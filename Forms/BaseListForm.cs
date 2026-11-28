namespace ComputerRepairManagement.Forms
{
    public abstract class BaseListForm<T> : Form where T : class
    {
        private readonly List<T> _items = new();
        private Action? _addAction;
        private Action<T>? _editAction;
        private Action<T>? _deleteAction;

        protected DataGridView ItemsGrid { get; }

        protected BaseListForm(string title)
        {
            Name = GetType().Name;
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(900, 500);
            MinimumSize = new Size(700, 400);

            ItemsGrid = new DataGridView
            {
                Name = "itemsGrid",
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

            var addButton = new Button { Name = "addButton", Text = "Добавить", AutoSize = true };
            var editButton = new Button { Name = "editButton", Text = "Изменить", AutoSize = true };
            var deleteButton = new Button { Name = "deleteButton", Text = "Удалить", AutoSize = true };
            var refreshButton = new Button { Name = "refreshButton", Text = "Обновить", AutoSize = true };
            var closeButton = new Button { Name = "closeButton", Text = "Закрыть", AutoSize = true };

            addButton.Click += (_, _) => _addAction?.Invoke();
            editButton.Click += (_, _) => InvokeWithSelected(_editAction);
            deleteButton.Click += (_, _) => InvokeWithSelected(_deleteAction);
            refreshButton.Click += (_, _) => RefreshItems();
            closeButton.Click += (_, _) => Close();

            var buttonsPanel = new FlowLayoutPanel
            {
                Name = "buttonsPanel",
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(8),
                Height = 46
            };
            buttonsPanel.Controls.Add(addButton);
            buttonsPanel.Controls.Add(editButton);
            buttonsPanel.Controls.Add(deleteButton);
            buttonsPanel.Controls.Add(refreshButton);
            buttonsPanel.Controls.Add(closeButton);

            Controls.Add(ItemsGrid);
            Controls.Add(buttonsPanel);

            Load += (_, _) => RefreshItems();
        }

        protected abstract IEnumerable<T> LoadItems();

        protected abstract void AddRow(T item);

        protected void EnableAdd(Action action) => _addAction = action;

        protected void EnableEdit(Action<T> action) => _editAction = action;

        protected void EnableDelete(Action<T> action) => _deleteAction = action;

        protected void DisableEdit()
        {
            _editAction = null;
            HideButton("editButton");
        }

        protected void DisableDelete()
        {
            _deleteAction = null;
            HideButton("deleteButton");
        }

        protected void RefreshItems()
        {
            try
            {
                _items.Clear();
                _items.AddRange(LoadItems());
                ItemsGrid.Rows.Clear();

                foreach (var item in _items)
                {
                    AddRow(item);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Ошибка загрузки данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void InvokeWithSelected(Action<T>? action)
        {
            if (action is null)
            {
                return;
            }

            var item = GetSelectedItem();
            if (item is null)
            {
                MessageBox.Show(
                    this,
                    "Выберите строку в таблице.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                action(item);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Ошибка операции",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private T? GetSelectedItem()
        {
            if (ItemsGrid.SelectedRows.Count == 0)
            {
                return null;
            }

            var index = ItemsGrid.SelectedRows[0].Index;
            return index >= 0 && index < _items.Count ? _items[index] : null;
        }

        private void HideButton(string name)
        {
            var button = Controls.Find(name, true).FirstOrDefault();
            if (button is not null)
            {
                button.Visible = false;
            }
        }
    }
}
