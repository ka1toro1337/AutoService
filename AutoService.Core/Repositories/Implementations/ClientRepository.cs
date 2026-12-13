
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class ClientRepository(AppDbContext context) : IClientRepository
{
    public async Task<List<Client>> GetAllAsync()
    {
        return await context.Clients
            .AsNoTracking()
            .OrderBy(x => x.LastName)
            .ToListAsync();
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        return await context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Client>> SearchAsync(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return await GetAllAsync();

        searchText = searchText.Trim();

        return await context.Clients
            .AsNoTracking()
            .Where(x =>
                x.LastName.Contains(searchText) ||
                x.Phone.Contains(searchText))
            .OrderBy(x => x.LastName)
            .ToListAsync();
    }

    public async Task AddAsync(Client client)
    {
        await context.Clients.AddAsync(client);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Client client)
    {
        context.Entry(client).State = EntityState.Modified;
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var client = await context.Clients.FindAsync(id);

        if (client is null)
            return;

        context.Clients.Remove(client);
        await context.SaveChangesAsync();
    }
}
