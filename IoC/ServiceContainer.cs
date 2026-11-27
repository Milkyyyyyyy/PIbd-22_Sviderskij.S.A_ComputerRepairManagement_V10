using Autofac;
using ComputerRepairManagement.Repositories;
using ComputerRepairManagement.Repositories.Stubs;
using ComputerRepairManagement.Reports;

namespace ComputerRepairManagement.IoC
{
    public static class ServiceContainer
    {
        public static IContainer BuildContainer()
        {
            var builder = new ContainerBuilder();

            builder.RegisterType<ClientRepositoryStub>().As<IClientRepository>().SingleInstance();
            builder.RegisterType<DeviceRepositoryStub>().As<IDeviceRepository>().SingleInstance();
            builder.RegisterType<MasterRepositoryStub>().As<IMasterRepository>().SingleInstance();
            builder.RegisterType<RepairTypeRepositoryStub>().As<IRepairTypeRepository>().SingleInstance();
            builder.RegisterType<PartRepositoryStub>().As<IPartRepository>().SingleInstance();
            builder.RegisterType<RepairOrderRepositoryStub>().As<IRepairOrderRepository>().SingleInstance();
            builder.RegisterType<RepairOperationRepositoryStub>().As<IRepairOperationRepository>().SingleInstance();
            builder.RegisterType<PartMovementRepositoryStub>().As<IPartMovementRepository>().SingleInstance();
            builder.RegisterType<FinishedWarehouseRepositoryStub>().As<IFinishedWarehouseRepository>().SingleInstance();
            builder.RegisterType<StoragePlaceRepositoryStub>().As<IStoragePlaceRepository>().SingleInstance();
            builder.RegisterType<StorageHistoryRepositoryStub>().As<IStorageHistoryRepository>().SingleInstance();
            builder.RegisterType<ReportService>().AsSelf().SingleInstance();

            builder.RegisterAssemblyTypes(typeof(ServiceContainer).Assembly)
                .Where(type => type.IsSubclassOf(typeof(Form)) && !type.IsAbstract)
                .AsSelf();

            return builder.Build();
        }
    }
}
