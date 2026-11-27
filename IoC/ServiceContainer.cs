using Autofac;
using ComputerRepairManagement.Data;
using ComputerRepairManagement.Repositories;
using ComputerRepairManagement.Repositories.EntityFramework;
using ComputerRepairManagement.Reports;
using ComputerRepairManagement.Reports.Export;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace ComputerRepairManagement.IoC
{
    public static class ServiceContainer
    {
        public static IContainer BuildContainer(IConfiguration configuration, ILogger logger)
        {
            var builder = new ContainerBuilder();

            builder.RegisterInstance(configuration).As<IConfiguration>().ExternallyOwned();
            builder.RegisterInstance(logger).As<ILogger>().ExternallyOwned();
            builder.RegisterType<DataContext>().AsSelf().InstancePerDependency().ExternallyOwned();
            builder.RegisterType<ClientRepository>().As<IClientRepository>().SingleInstance();
            builder.RegisterType<DeviceRepository>().As<IDeviceRepository>().SingleInstance();
            builder.RegisterType<MasterRepository>().As<IMasterRepository>().SingleInstance();
            builder.RegisterType<RepairTypeRepository>().As<IRepairTypeRepository>().SingleInstance();
            builder.RegisterType<PartRepository>().As<IPartRepository>().SingleInstance();
            builder.RegisterType<RepairOrderRepository>().As<IRepairOrderRepository>().SingleInstance();
            builder.RegisterType<RepairOperationRepository>().As<IRepairOperationRepository>().SingleInstance();
            builder.RegisterType<PartMovementRepository>().As<IPartMovementRepository>().SingleInstance();
            builder.RegisterType<FinishedWarehouseRepository>().As<IFinishedWarehouseRepository>().SingleInstance();
            builder.RegisterType<StoragePlaceRepository>().As<IStoragePlaceRepository>().SingleInstance();
            builder.RegisterType<StorageHistoryRepository>().As<IStorageHistoryRepository>().SingleInstance();
            builder.RegisterType<ReportService>().AsSelf().SingleInstance();
            builder.RegisterType<ReportOutput>().AsSelf().SingleInstance();
            builder.RegisterType<WordReferenceReport>().AsSelf().SingleInstance();
            builder.RegisterType<ExcelWarehouseReport>().AsSelf().SingleInstance();
            builder.RegisterType<PdfRepairReport>().AsSelf().SingleInstance();

            builder.RegisterAssemblyTypes(typeof(ServiceContainer).Assembly)
                .Where(type => type.IsSubclassOf(typeof(Form)) && !type.IsAbstract)
                .AsSelf();

            return builder.Build();
        }
    }
}
