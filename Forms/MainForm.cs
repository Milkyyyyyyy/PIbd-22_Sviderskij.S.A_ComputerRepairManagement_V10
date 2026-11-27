using Autofac;
using ComputerRepairManagement.Forms.Operations;
using ComputerRepairManagement.Forms.References;
using ComputerRepairManagement.Forms.Reports;

namespace ComputerRepairManagement.Forms
{
    public class MainForm : Form
    {
        private readonly ILifetimeScope _scope;

        public MainForm(ILifetimeScope scope)
        {
            _scope = scope;

            Name = "mainForm";
            Text = "Учет ремонта компьютерной техники";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(960, 600);
            MinimumSize = new Size(800, 500);

            var exitMenuItem = CreateExitMenu();
            exitMenuItem.Click += (_, _) => Close();

            var mainMenu = new MenuStrip { Name = "mainMenu" };
            mainMenu.Items.Add(CreateReferencesMenu());
            mainMenu.Items.Add(CreateOperationsMenu());
            mainMenu.Items.Add(CreateReportsMenu());
            mainMenu.Items.Add(exitMenuItem);

            var welcomeLabel = new Label
            {
                Name = "welcomeLabel",
                Text = "Выберите раздел в меню для работы со справочниками и операциями.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular)
            };

            Controls.Add(welcomeLabel);
            Controls.Add(mainMenu);
            MainMenuStrip = mainMenu;
        }

        private ToolStripMenuItem CreateReferencesMenu()
        {
            var menu = new ToolStripMenuItem("Справочники") { Name = "referencesMenu" };
            menu.DropDownItems.Add(CreateMenuItem("Клиенты", "clientsMenuItem", () => OpenForm<ClientListForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Устройства", "devicesMenuItem", () => OpenForm<DeviceListForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Мастера", "mastersMenuItem", () => OpenForm<MasterListForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Виды ремонта", "repairTypesMenuItem", () => OpenForm<RepairTypeListForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Запчасти", "partsMenuItem", () => OpenForm<PartListForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Склады", "warehousesMenuItem", () => OpenForm<FinishedWarehouseListForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Места хранения", "storagePlacesMenuItem", () => OpenForm<StoragePlaceListForm>()));
            return menu;
        }

        private ToolStripMenuItem CreateOperationsMenu()
        {
            var menu = new ToolStripMenuItem("Операции") { Name = "operationsMenu" };
            menu.DropDownItems.Add(CreateMenuItem("Заявки", "repairOrdersMenuItem", () => OpenForm<RepairOrderListForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Работы", "repairOperationsMenuItem", () => OpenForm<RepairOperationListForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Движения запчастей", "partMovementsMenuItem", () => OpenForm<PartMovementListForm>()));
            menu.DropDownItems.Add(CreateMenuItem("История хранения", "storageHistoryMenuItem", () => OpenForm<StorageHistoryListForm>()));
            return menu;
        }

        private ToolStripMenuItem CreateReportsMenu()
        {
            var menu = new ToolStripMenuItem("Отчёты") { Name = "reportsMenu" };
            menu.DropDownItems.Add(CreateMenuItem("Остатки запчастей по складам", "partsStockReportMenuItem", () => OpenForm<PartsStockReportForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Выручка за период", "revenueReportMenuItem", () => OpenForm<RevenueReportForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Занятость складов", "warehouseOccupancyReportMenuItem", () => OpenForm<WarehouseOccupancyReportForm>()));
            menu.DropDownItems.Add(new ToolStripSeparator());
            menu.DropDownItems.Add(CreateMenuItem("Справочники в Word", "wordReferenceReportMenuItem", () => OpenForm<WordReferenceReportForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Операции склада в Excel", "excelWarehouseReportMenuItem", () => OpenForm<ExcelWarehouseReportForm>()));
            menu.DropDownItems.Add(CreateMenuItem("Работы по видам ремонта в PDF", "pdfRepairReportMenuItem", () => OpenForm<PdfRepairReportForm>()));
            return menu;
        }

        private static ToolStripMenuItem CreateExitMenu()
        {
            return new ToolStripMenuItem("Выход")
            {
                Name = "exitMenuItem",
                ShortcutKeys = Keys.Alt | Keys.F4
            };
        }

        private static ToolStripMenuItem CreateMenuItem(string text, string name, Action action)
        {
            var item = new ToolStripMenuItem(text) { Name = name };
            item.Click += (_, _) => action();
            return item;
        }

        private void OpenForm<T>() where T : Form
        {
            try
            {
                using var form = _scope.Resolve<T>();
                form.ShowDialog(this);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Ошибка открытия формы",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
