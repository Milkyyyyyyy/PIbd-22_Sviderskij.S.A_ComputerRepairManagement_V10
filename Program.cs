using Autofac;
using ComputerRepairManagement.Forms;
using ComputerRepairManagement.IoC;

namespace ComputerRepairManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var container = ServiceContainer.BuildContainer();
            Application.Run(container.Resolve<MainForm>());
        }
    }
}
