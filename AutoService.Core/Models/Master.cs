namespace AutoService.Core.Models;

public class Master
{
    public int Id { get; set; }

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string Specialization { get; set; } = string.Empty;

    // Заявки, назначенные мастеру
    public ICollection<RepairOrder> RepairOrders { get; set; }
        = new List<RepairOrder>();
}