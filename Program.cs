using Autofac;
using ComputerRepairManagement.IoC;

namespace ComputerRepairManagement
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            using var container = ServiceContainer.BuildContainer();
            Application.Run(container.Resolve<Form1>());
        }
    }
}