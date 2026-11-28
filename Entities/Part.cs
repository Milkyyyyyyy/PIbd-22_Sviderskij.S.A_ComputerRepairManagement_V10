using ComputerRepairManagement.Utils;

public class Part
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Unit { get; private set; }
    public string? Description { get; private set; }

    private Part(int id, string name, string unit, string? description)
    {
        Id = id;
        Name = name;
        Unit = unit;
        Description = description;
    }

    public static Part Create(int id, string name, string unit, string? description)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID комплектующей");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название комплектующей не может быть пустым");
        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Единица измерения не может быть пустой");

        description = StringUtils.Normalize(description);
        return new Part(id, name.Trim(), unit.Trim(), description);
    }
}
