
using AutoService.Core.Enums;
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class RepairOrderRepository(AppDbContext context)
    : IRepairOrderRepository
{
    private IQueryable<RepairOrder> GetOrdersWithDetails()
    {
        return context.RepairOrders
            .Include(x => x.Client)
            .Include(x => x.Car)
            .Include(x => x.Master)
            .Include(x => x.OrderServices)
                .ThenInclude(x => x.Service);
    }

    public async Task<List<RepairOrder>> GetAllAsync()
    {
        return await GetOrdersWithDetails()
            .AsNoTracking()
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task<RepairOrder?> GetByIdAsync(int id)
    {
        return await GetOrdersWithDetails()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<RepairOrder>> GetByStatusAsync(
        OrderStatus status)
    {
        return await GetOrdersWithDetails()
            .AsNoTracking()
            .Where(x => x.Status == status)
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task<List<RepairOrder>> GetByPeriodAsync(
        DateTime startDate,
        DateTime endDate)
    {
        DateTime start = startDate.Date;
        DateTime endExclusive = endDate.Date.AddDays(1);

        return await GetOrdersWithDetails()
            .AsNoTracking()
            .Where(x =>
                x.DateReceived >= start &&
                x.DateReceived < endExclusive)
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task<List<RepairOrder>> SearchAsync(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return await GetAllAsync();

        searchText = searchText.Trim();

        return await GetOrdersWithDetails()
            .AsNoTracking()
            .Where(x =>
                x.Car.LicensePlate.Contains(searchText) ||
                x.Client.LastName.Contains(searchText))
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task AddAsync(RepairOrder order)
    {
        await context.RepairOrders.AddAsync(order);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(RepairOrder order)
    {
        context.Entry(order).State = EntityState.Modified;
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var order = await context.RepairOrders.FindAsync(id);

        if (order is null)
            return;

        context.RepairOrders.Remove(order);
        await context.SaveChangesAsync();
    }
}
