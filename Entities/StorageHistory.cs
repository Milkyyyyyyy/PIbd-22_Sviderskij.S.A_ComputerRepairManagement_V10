public class StorageHistory
{
    [System.ComponentModel.DataAnnotations.Key]
    public int Id { get; private set; }
    public int OrderId { get; private set; }
    public int PlaceId { get; private set; }
    public DateTime StoredAt { get; private set; }
    public DateTime? RemovedAt { get; private set; }

    protected StorageHistory()
    {
    }

    private StorageHistory(int id, int orderId, int placeId, DateTime storedAt, DateTime? removedAt)
    {
        Id = id;
        OrderId = orderId;
        PlaceId = placeId;
        StoredAt = storedAt;
        RemovedAt = removedAt;
    }

    public static StorageHistory Create(int id, int orderId, int placeId, DateTime storedAt, DateTime? removedAt)
    {
        if (id < 0)
            throw new ArgumentException("Некорректный ID записи хранения");
        if (orderId < 0)
            throw new ArgumentException("Некорректный ID заказа");
        if (placeId < 0)
            throw new ArgumentException("Некорректный ID складского места");
        var history = new StorageHistory(id, orderId, placeId, storedAt, null);
        if (removedAt.HasValue)
        {
            history.MarkRemoved(removedAt.Value);
        }

        return history;
    }

    internal void MarkRemoved(DateTime removedAt)
    {
        if (removedAt < StoredAt)
            throw new ArgumentException("Дата удаления со склада не может быть раньше даты размещения");

        RemovedAt = removedAt;
    }
}
