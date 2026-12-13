
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class CarRepository(AppDbContext context) : ICarRepository
{
    public async Task<List<Car>> GetAllAsync()
    {
        return await context.Cars
            .AsNoTracking()
            .Include(x => x.Client)
            .OrderBy(x => x.LicensePlate)
            .ToListAsync();
    }

    public async Task<Car?> GetByIdAsync(int id)
    {
        return await context.Cars
            .AsNoTracking()
            .Include(x => x.Client)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Car>> GetByClientIdAsync(int clientId)
    {
        return await context.Cars
            .AsNoTracking()
            .Where(x => x.ClientId == clientId)
            .OrderBy(x => x.LicensePlate)
            .ToListAsync();
    }

    public async Task<List<Car>> SearchByLicensePlateAsync(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return await GetAllAsync();

        searchText = searchText.Trim();

        return await context.Cars
            .AsNoTracking()
            .Include(x => x.Client)
            .Where(x => x.LicensePlate.Contains(searchText))
            .OrderBy(x => x.LicensePlate)
            .ToListAsync();
    }

    public async Task AddAsync(Car car)
    {
        await context.Cars.AddAsync(car);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Car car)
    {
        context.Entry(car).State = EntityState.Modified;
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var car = await context.Cars.FindAsync(id);

        if (car is null)
            return;

        context.Cars.Remove(car);
        await context.SaveChangesAsync();
    }
}
