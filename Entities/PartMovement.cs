public class PartMovement
{
    public int Id { get; private set; }
    public int PartId { get; private set; }
    public int? OperationId { get; private set; }
    public MovementType MovementType { get; private set; }
    public int Quantity { get; private set; }
    public DateTime MovementDate { get; private set; }

    private PartMovement(int id, int partId, int? operationId, MovementType movementType, int quantity, DateTime movementDate)
    {
        Id = id;
        PartId = partId;
        OperationId = operationId;
        MovementType = movementType;
        Quantity = quantity;
        MovementDate = movementDate;
    }

    public static PartMovement Create(int id, int partId, int? operationId, MovementType movementType, int quantity, DateTime movementDate)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID движения");
        if (partId < 0)
            throw new ArgumentException("Некорректный ID комплектующей");
        if (operationId.HasValue && operationId.Value < 0)
            throw new ArgumentException("Некорректный ID операции");
        if (quantity <= 0)
            throw new ArgumentException("Количество должно быть больше нуля");

        return new PartMovement(id, partId, operationId, movementType, quantity, movementDate);
    }
}
