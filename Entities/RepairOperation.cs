using ComputerRepairManagement.Utils;

public class RepairOperation
{
    public int Id { get; private set; }
    public int OrderId { get; private set; }
    public int RepairTypeId { get; private set; }
    public int MasterId { get; private set; }
    public DateTime PerformedAt { get; private set; }
    public decimal Price { get; private set; }
    public string? Notes { get; private set; }

    private RepairOperation(int id, int orderId, int repairTypeId, int masterId, DateTime performedAt, decimal price, string? notes)
    {
        Id = id;
        OrderId = orderId;
        RepairTypeId = repairTypeId;
        MasterId = masterId;
        PerformedAt = performedAt;
        Price = price;
        Notes = notes;
    }

    public static RepairOperation Create(int id, int orderId, int repairTypeId, int masterId, DateTime performedAt, decimal price, string? notes)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID операции");
        if (orderId < 0)
            throw new ArgumentException("Некорректный ID заказа");
        if (repairTypeId < 0)
            throw new ArgumentException("Некорректный ID вида ремонта");
        if (masterId < 0)
            throw new ArgumentException("Некорректный ID мастера");
        if (price < 0)
            throw new ArgumentException("Стоимость не может быть отрицательной");

        notes = StringUtils.Normalize(notes);
        return new RepairOperation(id, orderId, repairTypeId, masterId, performedAt, price, notes);
    }
}
