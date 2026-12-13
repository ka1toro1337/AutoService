
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class RepairOrderRepository : IRepairOrderRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public RepairOrderRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<RepairOrder>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await GetOrdersWithDetails(context)
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task<RepairOrder?> GetByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await GetOrdersWithDetails(context)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<RepairOrder>> GetByStatusAsync(
        AutoService.Core.Enums.OrderStatus status)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await GetOrdersWithDetails(context)
            .Where(x => x.Status == status)
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task<List<RepairOrder>> GetByPeriodAsync(
        DateTime startDate,
        DateTime endDate)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        DateTime exclusiveEndDate = endDate.Date.AddDays(1);

        return await GetOrdersWithDetails(context)
            .Where(x =>
                x.DateReceived >= startDate.Date &&
                x.DateReceived < exclusiveEndDate)
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task AddAsync(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        await using var context = await _contextFactory.CreateDbContextAsync();

        await context.RepairOrders.AddAsync(order);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        await using var context = await _contextFactory.CreateDbContextAsync();

        context.RepairOrders.Update(order);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var order = await context.RepairOrders.FindAsync(id);

        if (order is null)
            return;

        context.RepairOrders.Remove(order);
        await context.SaveChangesAsync();
    }

    private static IQueryable<RepairOrder> GetOrdersWithDetails(
        AppDbContext context)
    {
        return context.RepairOrders
            .AsNoTracking()
            .Include(x => x.Client)
            .Include(x => x.Car)
            .Include(x => x.Master)
            .Include(x => x.OrderServices)
                .ThenInclude(x => x.Service);
    }

    public async Task<List<RepairOrder>> SearchAsync(string searchTerm)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        searchTerm = searchTerm.Trim();

        return await GetOrdersWithDetails(context)
            .Where(x =>
                x.Car.LicensePlate.Contains(searchTerm) ||
                x.Client.LastName.Contains(searchTerm))
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }
}
