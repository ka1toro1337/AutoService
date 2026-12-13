
using AutoService.Core.Models;

namespace AutoService.Core.Services.Interfaces;

public interface IServiceService
{
    Task<List<Service>> GetAllAsync();

    Task<Service?> GetByIdAsync(int id);

    Task AddAsync(Service service);

    Task UpdateAsync(Service service);

    Task DeleteAsync(int id);
}
