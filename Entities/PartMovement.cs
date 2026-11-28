public class PartMovement
{
    [System.ComponentModel.DataAnnotations.Key]
    public int Id { get; private set; }
    public int PartId { get; private set; }
    public int WarehouseId { get; private set; }
    public int? OperationId { get; private set; }
    public MovementType MovementType { get; private set; }
    public int Quantity { get; private set; }
    public DateTime MovementDate { get; private set; }

    [System.ComponentModel.DataAnnotations.Schema.ForeignKey(nameof(PartId))]
    public Part Part { get; private set; } = null!;

    [System.ComponentModel.DataAnnotations.Schema.ForeignKey(nameof(OperationId))]
    public RepairOperation? Operation { get; private set; }

    protected PartMovement()
    {
    }

    private PartMovement(
        int id,
        int partId,
        int warehouseId,
        int? operationId,
        MovementType movementType,
        int quantity,
        DateTime movementDate)
    {
        Id = id;
        PartId = partId;
        WarehouseId = warehouseId;
        OperationId = operationId;
        MovementType = movementType;
        Quantity = quantity;
        MovementDate = movementDate;
    }

    public static PartMovement Create(
        int id,
        int partId,
        int warehouseId,
        int? operationId,
        MovementType movementType,
        int quantity,
        DateTime movementDate)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID движения");
        if (partId < 0)
            throw new ArgumentException("Некорректный ID комплектующей");
        if (warehouseId < 0)
            throw new ArgumentException("Некорректный ID склада");
        if (operationId.HasValue && operationId.Value < 0)
            throw new ArgumentException("Некорректный ID операции");
        if (quantity <= 0)
            throw new ArgumentException("Количество должно быть больше нуля");

        return new PartMovement(id, partId, warehouseId, operationId, movementType, quantity, movementDate);
    }
}
