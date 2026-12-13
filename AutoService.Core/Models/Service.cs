namespace AutoService.Core.Models;

public class Service
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    // Использования услуги в заявках
    public ICollection<OrderService> OrderServices { get; set; }
        = new List<OrderService>();
}