using ComputerRepairManagement.Utils;

public class RepairType
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }

    private RepairType(int id, string name, string? description)
    {
        Id = id;
        Name = name;
        Description = description;
    }

    public static RepairType Create(int id, string name, string? description)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID вида ремонта");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название вида ремонта не может быть пустым");

        description = StringUtils.Normalize(description);
        return new RepairType(id, name.Trim(), description);
    }
}
