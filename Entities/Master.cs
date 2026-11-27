using ComputerRepairManagement.Utils;

public class Master
{
    [System.ComponentModel.DataAnnotations.Key]
    public int Id { get; private set; }
    [System.ComponentModel.DataAnnotations.Required]
    public string FullName { get; private set; } = null!;
    public string? Phone { get; private set; }

    protected Master()
    {
    }

    private Master(int id, string fullName, string? phone)
    {
        Id = id;
        FullName = fullName;
        Phone = phone;
    }

    public static Master Create(int id, string fullName, string? phone)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID мастера");
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Имя мастера не может быть пустым");

        phone = StringUtils.Normalize(phone);
        return new Master(id, fullName.Trim(), phone);
    }
}
