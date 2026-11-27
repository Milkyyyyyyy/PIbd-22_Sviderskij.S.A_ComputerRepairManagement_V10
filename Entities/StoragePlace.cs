public class StoragePlace
{
    [System.ComponentModel.DataAnnotations.Key]
    public int Id { get; private set; }
    public int WarehouseId { get; private set; }
    public int PlaceNumber { get; private set; }

    protected StoragePlace()
    {
    }

    private StoragePlace(int id, int warehouseId, int placeNumber)
    {
        Id = id;
        WarehouseId = warehouseId;
        PlaceNumber = placeNumber;
    }

    public static StoragePlace Create(int id, int warehouseId, int placeNumber)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID складского места");
        if (warehouseId < 0)
            throw new ArgumentException("Некорректный ID склада");
        if (placeNumber <= 0)
            throw new ArgumentException("Номер складского места должен быть больше нуля");

        return new StoragePlace(id, warehouseId, placeNumber);
    }
}
