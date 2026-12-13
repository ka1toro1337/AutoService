using AutoService.Core.Enums;

namespace AutoService.Core.Models;

public class RepairOrder
{
    public int Id { get; set; }

    public DateTime DateReceived { get; set; } = DateTime.Now;

    public string FaultDescription { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.New;

    // Клиент
    public int ClientId { get; set; }

    public Client Client { get; set; } = null!;

    // Автомобиль
    public int CarId { get; set; }

    public Car Car { get; set; } = null!;

    // Мастер может отсутствовать у новой заявки
    public int? MasterId { get; set; }

    public Master? Master { get; set; }

    // Услуги, добавленные в заявку
    public ICollection<OrderService> OrderServices { get; set; }
        = new List<OrderService>();

    // Общая стоимость заявки
    public decimal TotalAmount =>
        OrderServices.Sum(x => x.PriceAtCreation * x.Quantity);
}