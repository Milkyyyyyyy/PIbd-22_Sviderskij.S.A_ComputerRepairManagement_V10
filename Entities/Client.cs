using ComputerRepairManagement.Utils;

public class Client { 
    [System.ComponentModel.DataAnnotations.Key]
    public int Id { get; private set; }
    [System.ComponentModel.DataAnnotations.Required]
    public string FullName { get; private set; } = null!;
    public string? Phone { get; private set;  }
    protected Client()
    {
    }

    private Client(int id, string fullName, string? phone)
    {
        Id = id;
        FullName = fullName;
        Phone = phone;
    }

    public static Client Create( int id, string fullName, string? phone) {
        if (id < 0)
            throw new ArgumentException("Неккоректный ID клинета");
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Имя клиента не может быть пустым");

        phone = StringUtils.Normalize(phone);
        return new Client(id, fullName.Trim(), phone);
    }
}
