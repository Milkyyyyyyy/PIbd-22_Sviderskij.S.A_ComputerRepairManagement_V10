using Autofac;
using ComputerRepairManagement.Data;
using ComputerRepairManagement.Forms;
using ComputerRepairManagement.IoC;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ComputerRepairManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                using var configuration = DataContextFactory.LoadConfiguration();
                Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();

                using var container = ServiceContainer.BuildContainer(configuration, Log.Logger);
                using (var context = container.Resolve<DataContext>())
                {
                    context.Database.Migrate();
                }

                Log.Information("Приложение запущено");
                Application.Run(container.Resolve<MainForm>());
            }
            catch (Exception exception)
            {
                Log.Fatal(exception, "Ошибка приложения");
                MessageBox.Show(exception.Message, "Ошибка приложения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
