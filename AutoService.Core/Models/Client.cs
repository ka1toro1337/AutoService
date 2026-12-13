using System.Runtime.ConstrainedExecution;

namespace AutoService.Core.Models;

public class Client
{
    public int Id { get; set; }

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string? Patronymic { get; set; }

    public string Phone { get; set; } = string.Empty;

    // Навигационные свойства
    public ICollection<Car> Cars { get; set; } = new List<Car>();

    public ICollection<RepairOrder> RepairOrders { get; set; }
        = new List<RepairOrder>();
}