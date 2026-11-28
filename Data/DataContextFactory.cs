using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ComputerRepairManagement.Data
{
    public sealed class DataContextFactory : IDesignTimeDbContextFactory<DataContext>
    {
        public DataContext CreateDbContext(string[] args) => new(LoadConfiguration());

        internal static ConfigurationManager LoadConfiguration()
        {
            var configuration = new ConfigurationManager();
            configuration.SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables();
            return configuration;
        }
    }
}
