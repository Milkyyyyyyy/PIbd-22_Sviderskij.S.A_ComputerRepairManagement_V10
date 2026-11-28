using ComputerRepairManagement.Utils;

public class FinishedWarehouse
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Address { get; private set; }

    private FinishedWarehouse(int id, string name, string? address)
    {
        Id = id;
        Name = name;
        Address = address;
    }

    public static FinishedWarehouse Create(int id, string name, string? address)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID склада");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название склада не может быть пустым");

        address = StringUtils.Normalize(address);
        return new FinishedWarehouse(id, name.Trim(), address);
    }
}
