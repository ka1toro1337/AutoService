
using AutoService.Core.Enums;
using AutoService.Core.Models;

namespace AutoService.Core.Repositories.Interfaces;

public interface IRepairOrderRepository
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

    Task DeleteAsync(int id);
}
