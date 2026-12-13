
using AutoService.Core.Models;

namespace AutoService.Core.Repositories.Interfaces;

public interface IClientRepository
{
    Task<List<Client>> GetAllAsync();

    Task<Client?> GetByIdAsync(int id);

    Task<List<Client>> SearchAsync(string searchText);

    Task AddAsync(Client client);

    Task UpdateAsync(Client client);

    Task DeleteAsync(int id);
}
