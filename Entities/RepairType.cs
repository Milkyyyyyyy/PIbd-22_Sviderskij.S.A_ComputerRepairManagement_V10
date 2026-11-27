using ComputerRepairManagement.Utils;

public class RepairType
{
    [System.ComponentModel.DataAnnotations.Key]
    public int Id { get; private set; }
    [System.ComponentModel.DataAnnotations.Required]
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    protected RepairType()
    {
    }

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
