
using AutoService.Core.Models;

namespace AutoService.Core.Services.Interfaces;

public interface IClientService
{
    Task<List<Client>> GetAllAsync();

    Task<Client?> GetByIdAsync(int id);

    Task<List<Client>> SearchAsync(string searchTerm);

    Task AddAsync(Client client);

    Task UpdateAsync(Client client);

    Task DeleteAsync(int id);
}
