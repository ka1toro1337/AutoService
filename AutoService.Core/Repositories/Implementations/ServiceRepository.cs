
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class ServiceRepository(AppDbContext context) : IServiceRepository
{
    public async Task<List<Service>> GetAllAsync()
    {
        return await context.Services
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<Service?> GetByIdAsync(int id)
    {
        return await context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Service service)
    {
        await context.Services.AddAsync(service);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Service service)
    {
        context.Entry(service).State = EntityState.Modified;
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var service = await context.Services.FindAsync(id);

        if (service is null)
            return;

        context.Services.Remove(service);
        await context.SaveChangesAsync();
    }
}
