
using AutoService.Core.Models;

namespace AutoService.Core.Repositories.Interfaces;

public interface IServiceRepository
{
    Task<List<Service>> GetAllAsync();

    Task<Service?> GetByIdAsync(int id);

    Task AddAsync(Service service);

    Task UpdateAsync(Client client);

    Task DeleteAsync(int id);
}
