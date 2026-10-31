using ComputerRepairManagement.Utils;

public class Master
{
    public int Id { get; private set; }
    public string FullName { get; private set; }
    public string? Phone { get; private set; }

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
