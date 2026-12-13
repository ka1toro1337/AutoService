
using AutoService.Core.Enums;
using AutoService.Core.Models;

namespace AutoService.Core.Services.Interfaces;

public interface IRepairOrderService
{
    Task<List<RepairOrder>> GetAllAsync();

    Task<RepairOrder?> GetByIdAsync(int id);

    Task<List<RepairOrder>> GetByStatusAsync(OrderStatus status);

    Task<List<RepairOrder>> GetByPeriodAsync(
        DateTime startDate,
        DateTime endDate);

    Task<List<RepairOrder>> SearchAsync(string searchText);

    Task AddAsync(RepairOrder order);

    Task UpdateAsync(RepairOrder order);

    Task ChangeStatusAsync(int orderId, OrderStatus newStatus);

    Task DeleteAsync(int id);
}
