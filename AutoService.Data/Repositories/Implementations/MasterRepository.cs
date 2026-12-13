
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class MasterRepository : IMasterRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public MasterRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Master>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Masters
            .AsNoTracking()
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync();
    }

    public async Task<Master?> GetByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Masters
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Master>> SearchAsync(string searchTerm)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await context.Masters
                .AsNoTracking()
                .OrderBy(x => x.LastName)
                .ToListAsync();
        }

        searchTerm = searchTerm.Trim();

        return await context.Masters
            .AsNoTracking()
            .Where(x =>
                x.LastName.Contains(searchTerm) ||
                x.FirstName.Contains(searchTerm) ||
                x.Specialization.Contains(searchTerm))
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync();
    }

    public async Task AddAsync(Master master)
    {
        ArgumentNullException.ThrowIfNull(master);

        await using var context = await _contextFactory.CreateDbContextAsync();

        await context.Masters.AddAsync(master);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Master master)
    {
        ArgumentNullException.ThrowIfNull(master);

        await using var context = await _contextFactory.CreateDbContextAsync();

        context.Masters.Update(master);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var master = await context.Masters.FindAsync(id);

        if (master is null)
            return;

        context.Masters.Remove(master);
        await context.SaveChangesAsync();
    }
}
