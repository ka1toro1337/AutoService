namespace AutoService.Core.Models;

public class OrderService
{
    public int Id { get; set; }

    // Заявка
    public int RepairOrderId { get; set; }

    public RepairOrder RepairOrder { get; set; } = null!;

    // Услуга из прайс-листа
    public int ServiceId { get; set; }

    public Service Service { get; set; } = null!;

    // Количество услуги
    public int Quantity { get; set; }

    // Цена на момент добавления услуги в заявку
    public decimal PriceAtCreation { get; set; }

    public decimal LineTotal => PriceAtCreation * Quantity;
}