
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class ServiceRepository : IServiceRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public ServiceRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Service>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Services
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<Service?> GetByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Service>> SearchAsync(string searchTerm)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await context.Services
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        searchTerm = searchTerm.Trim();

        return await context.Services
            .AsNoTracking()
            .Where(x => x.Name.Contains(searchTerm))
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task AddAsync(Service service)
    {
        ArgumentNullException.ThrowIfNull(service);

        await using var context = await _contextFactory.CreateDbContextAsync();

        await context.Services.AddAsync(service);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Service service)
    {
        ArgumentNullException.ThrowIfNull(service);

        await using var context = await _contextFactory.CreateDbContextAsync();

        context.Services.Update(service);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var service = await context.Services.FindAsync(id);

        if (service is null)
            return;

        context.Services.Remove(service);
        await context.SaveChangesAsync();
    }
}
