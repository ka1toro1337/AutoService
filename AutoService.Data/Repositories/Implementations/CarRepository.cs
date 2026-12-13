
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class CarRepository : ICarRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public CarRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Car>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Cars
            .AsNoTracking()
            .Include(x => x.Client)
            .OrderBy(x => x.Brand)
            .ThenBy(x => x.Model)
            .ToListAsync();
    }


    public async Task<Car?> GetByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Cars
            .AsNoTracking()
            .Include(x => x.Client)
            .Include(x => x.RepairOrders)
            .FirstOrDefaultAsync(x => x.Id == id);
    }


    public async Task<Car?> GetByLicensePlateAsync(string licensePlate)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Cars
            .AsNoTracking()
            .Include(x => x.Client)
            .FirstOrDefaultAsync(x => x.LicensePlate == licensePlate);
    }

    public async Task AddAsync(Car car)
    {
        ArgumentNullException.ThrowIfNull(car);

        await using var context = await _contextFactory.CreateDbContextAsync();

        await context.Cars.AddAsync(car);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Car car)
    {
        ArgumentNullException.ThrowIfNull(car);

        await using var context = await _contextFactory.CreateDbContextAsync();

        context.Cars.Update(car);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var car = await context.Cars.FindAsync(id);

        if (car is null)
            return;

        context.Cars.Remove(car);
        await context.SaveChangesAsync();
    }

    public async Task<List<Car>> GetByClientIdAsync(int clientId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Cars
            .AsNoTracking()
            .Where(x => x.ClientId == clientId)
            .OrderBy(x => x.Brand)
            .ThenBy(x => x.Model)
            .ToListAsync();
    }

    public async Task<List<Car>> SearchByLicensePlateAsync(string searchTerm)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        searchTerm = searchTerm.Trim();

        return await context.Cars
            .AsNoTracking()
            .Include(x => x.Client)
            .Where(x => x.LicensePlate.Contains(searchTerm))
            .OrderBy(x => x.LicensePlate)
            .ToListAsync();
    }
}
