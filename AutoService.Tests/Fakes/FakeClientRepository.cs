
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;

namespace AutoService.Tests.Fakes;

public class FakeClientRepository : IClientRepository
{
    private readonly List<Client> _clients = [];

    public Task<List<Client>> GetAllAsync()
    {
        return Task.FromResult(_clients.ToList());
    }

    public Task<Client?> GetByIdAsync(int id)
    {
        var client = _clients.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(client);
    }

    public Task<List<Client>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return GetAllAsync();

        var result = _clients
            .Where(x =>
                x.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                x.Phone.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult(result);
    }

    public Task AddAsync(Client client)
    {
        client.Id = _clients.Count == 0
            ? 1
            : _clients.Max(x => x.Id) + 1;

        _clients.Add(client);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Client client)
    {
        var index = _clients.FindIndex(x => x.Id == client.Id);

        if (index >= 0)
            _clients[index] = client;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var client = _clients.FirstOrDefault(x => x.Id == id);

        if (client is not null)
            _clients.Remove(client);

        return Task.CompletedTask;
    }
}
