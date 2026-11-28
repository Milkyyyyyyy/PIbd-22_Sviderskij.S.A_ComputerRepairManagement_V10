using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Configuration;

namespace ComputerRepairManagement.Data
{
    public sealed class DataContext(IConfiguration configuration) : DbContext
    {
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Device> Devices => Set<Device>();
        public DbSet<Master> Masters => Set<Master>();
        public DbSet<RepairType> RepairTypes => Set<RepairType>();
        public DbSet<Part> Parts => Set<Part>();
        public DbSet<FinishedWarehouse> FinishedWarehouses => Set<FinishedWarehouse>();
        public DbSet<StoragePlace> StoragePlaces => Set<StoragePlace>();
        public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
        public DbSet<RepairOperation> RepairOperations => Set<RepairOperation>();
        public DbSet<PartMovement> PartMovements => Set<PartMovement>();
        public DbSet<StorageHistory> StorageHistories => Set<StorageHistory>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = configuration.GetConnectionString("ComputerRepair")
                ?? throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:ComputerRepair.");

            optionsBuilder.UseNpgsql(connectionString);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Формы и отчёты работают с календарным временем мастерской.
            configurationBuilder.Properties<DateTime>()
                .HaveColumnType("timestamp without time zone")
                .HaveConversion<CalendarDateTimeConverter>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Device>()
                .HasOne<Client>().WithMany().HasForeignKey(device => device.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RepairOrder>()
                .HasOne<Device>().WithMany().HasForeignKey(order => order.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RepairOperation>(entity =>
            {
                entity.HasOne<RepairOrder>().WithMany().HasForeignKey(operation => operation.OrderId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<RepairType>().WithMany().HasForeignKey(operation => operation.RepairTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Master>().WithMany().HasForeignKey(operation => operation.MasterId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // У операции может быть несколько деталей, а у детали — несколько операций.
            // Движения без операции учитывают самостоятельные приходы и списания.
            modelBuilder.Entity<PartMovement>(entity =>
            {
                entity.HasOne(movement => movement.Part).WithMany(part => part.Movements)
                    .HasForeignKey(movement => movement.PartId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(movement => movement.Operation).WithMany(operation => operation.PartMovements)
                    .HasForeignKey(movement => movement.OperationId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<FinishedWarehouse>().WithMany().HasForeignKey(movement => movement.WarehouseId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(movement => new { movement.PartId, movement.WarehouseId });
            });

            modelBuilder.Entity<StoragePlace>(entity =>
            {
                entity.HasOne<FinishedWarehouse>().WithMany().HasForeignKey(place => place.WarehouseId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(place => new { place.WarehouseId, place.PlaceNumber }).IsUnique();
            });

            modelBuilder.Entity<StorageHistory>(entity =>
            {
                entity.HasOne<RepairOrder>().WithMany().HasForeignKey(history => history.OrderId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<StoragePlace>().WithMany().HasForeignKey(history => history.PlaceId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(history => history.PlaceId, "IX_StorageHistories_ActivePlace")
                    .IsUnique().HasFilter("\"RemovedAt\" IS NULL");
                entity.HasIndex(history => history.OrderId, "IX_StorageHistories_ActiveOrder")
                    .IsUnique().HasFilter("\"RemovedAt\" IS NULL");
            });
        }

        private sealed class CalendarDateTimeConverter : ValueConverter<DateTime, DateTime>
        {
            public CalendarDateTimeConverter()
                : base(value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified), value => value)
            {
            }
        }
    }
}
