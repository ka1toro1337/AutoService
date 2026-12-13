
using AutoService.Core.Models;

namespace AutoService.Core.Repositories.Interfaces;

public interface IMasterRepository
{
    Task<List<Master>> GetAllAsync();

    Task<Master?> GetByIdAsync(int id);

    Task AddAsync(Master master);

    Task UpdateAsync(Master master);

    Task DeleteAsync(int id);
}
