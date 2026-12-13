namespace AutoService.Core.Models;

public class Car
{
    public int Id { get; set; }

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    public string LicensePlate { get; set; } = string.Empty;

    // Внешний ключ владельца
    public int ClientId { get; set; }

    // Навигационное свойство владельца
    public Client Client { get; set; } = null!;

    // Заявки, оформленные для автомобиля
    public ICollection<RepairOrder> RepairOrders { get; set; }
        = new List<RepairOrder>();
}