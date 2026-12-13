
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class MasterRepository(AppDbContext context) : IMasterRepository
{
    public async Task<List<Master>> GetAllAsync()
    {
        return await context.Masters
            .AsNoTracking()
            .OrderBy(x => x.LastName)
            .ToListAsync();
    }

    public async Task<Master?> GetByIdAsync(int id)
    {
        return await context.Masters
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Master master)
    {
        await context.Masters.AddAsync(master);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Master master)
    {
        context.Entry(master).State = EntityState.Modified;
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var master = await context.Masters.FindAsync(id);

        if (master is null)
            return;

        context.Masters.Remove(master);
        await context.SaveChangesAsync();
    }
}
