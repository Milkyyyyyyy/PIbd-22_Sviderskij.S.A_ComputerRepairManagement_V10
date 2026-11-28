using ComputerRepairManagement.Utils;

public class Device {
    [System.ComponentModel.DataAnnotations.Key]
    public int Id { get; private set; }
    public int ClientId { get; private set; }
    [System.ComponentModel.DataAnnotations.Required]
    public string DeviceType { get; private set; } = null!;
    public string? Brand { get; private set; }
    public string? Model { get; private set; }
    public string? SerialNumber { get; private set; }
    public string? Description { get; private set; }

    protected Device()
    {
    }

    private Device(int id, int clientId, string deviceType, string? brand, string? model, string? serialNumber, string? description) {
        Id = id;
        ClientId = clientId;
        DeviceType = deviceType;
        Brand = brand;
        Model = model;
        SerialNumber = serialNumber;
        Description = description;
    }
    public static Device Create(int id, int clientId, string deviceType, string? brand, string? model, string? serialNumber, string? description) {
        if (id < 0)
            throw new ArgumentException("Некорректный ID техники");
        if (clientId < 0)
            throw new ArgumentException("Некорректный ID владельца техники");
        if (string.IsNullOrWhiteSpace(deviceType))
            throw new ArgumentException("Тип техники не может быть пустым");

        brand = StringUtils.Normalize(brand);
        model = StringUtils.Normalize(model);
        serialNumber = StringUtils.Normalize(serialNumber);
        description = StringUtils.Normalize(description);

        return new Device(id, clientId, deviceType.Trim(), brand, model, serialNumber, description);
    }
}
