using ComputerRepairManagement.Utils;

public class FinishedWarehouse
{
    [System.ComponentModel.DataAnnotations.Key]
    public int Id { get; private set; }
    [System.ComponentModel.DataAnnotations.Required]
    public string Name { get; private set; } = null!;
    public string? Address { get; private set; }
    public int Capacity { get; private set; }

    protected FinishedWarehouse()
    {
    }

    private FinishedWarehouse(int id, string name, string? address, int capacity)
    {
        Id = id;
        Name = name;
        Address = address;
        Capacity = capacity;
    }

    public static FinishedWarehouse Create(int id, string name, string? address, int capacity)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID склада");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название склада не может быть пустым");
        if (capacity <= 0)
            throw new ArgumentException("Количество мест на складе должно быть больше нуля");

        address = StringUtils.Normalize(address);
        return new FinishedWarehouse(id, name.Trim(), address, capacity);
    }
}
