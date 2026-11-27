namespace ComputerRepairManagement.Reports
{
    public record StockReportRow(
        string WarehouseName,
        string PartName,
        string Unit,
        int Quantity);

    public record RevenueReportRow(
        string GroupName,
        int OperationsCount,
        decimal Revenue);

    public record WarehouseOccupancyRow(
        string WarehouseName,
        int Capacity,
        int PlacesCount,
        int OccupiedCount,
        int FreeCount);
}
