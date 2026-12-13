
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class ClientRepository : IClientRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public ClientRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Client>> GetAllAsync()
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Clients
            .AsNoTracking()
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync();
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        return await context.Clients
            .AsNoTracking()
            .Include(x => x.Cars)
            .Include(x => x.RepairOrders)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Client>> SearchAsync(string searchTerm)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await context.Clients
                .AsNoTracking()
                .OrderBy(x => x.LastName)
                .ToListAsync();
        }

        searchTerm = searchTerm.Trim();

        return await context.Clients
            .AsNoTracking()
            .Where(x =>
                x.LastName.Contains(searchTerm) ||
                x.Phone.Contains(searchTerm))
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync();
    }

    public async Task AddAsync(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        await context.Clients.AddAsync(client);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        await using var context =
            await _contextFactory.CreateDbContextAsync();

        context.Clients.Update(client);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync();

        var client = await context.Clients.FindAsync(id);

        if (client is null)
            return;

        context.Clients.Remove(client);
        await context.SaveChangesAsync();
    }
}
