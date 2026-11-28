using ComputerRepairManagement.Utils;

public class RepairOrder
{
    [System.ComponentModel.DataAnnotations.Key]
    public int Id { get; private set; }
    public int DeviceId { get; private set; }
    public DateTime AcceptedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public OrderStatus Status { get; private set; }
    public ReceivedAccessories Accessories { get; private set; }
    public string? ProblemDescription { get; private set; }

    protected RepairOrder()
    {
    }

    private RepairOrder(int id, int deviceId, DateTime acceptedAt, DateTime? completedAt, OrderStatus status, string? problemDescription, ReceivedAccessories accessories)
    {
        Id = id;
        DeviceId = deviceId;
        AcceptedAt = acceptedAt;
        CompletedAt = completedAt;
        Status = status;
        ProblemDescription = problemDescription;
        Accessories = accessories;
    }

    public static RepairOrder Create(int id, int deviceId, DateTime acceptedAt, DateTime? completedAt, OrderStatus status, string? problemDescription, ReceivedAccessories accessories = ReceivedAccessories.None)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID заказа");
        if (deviceId < 0)
            throw new ArgumentException("Некорректный ID техники");
        if (completedAt.HasValue && completedAt.Value < acceptedAt)
            throw new ArgumentException("Дата завершения не может быть раньше даты приема");

        problemDescription = StringUtils.Normalize(problemDescription);
        return new RepairOrder(id, deviceId, acceptedAt, completedAt, status, problemDescription, accessories);
    }
}
