
using AutoService.Core.Models;

namespace AutoService.Core.Repositories.Interfaces;

public interface ICarRepository
{
    Task<List<Car>> GetAllAsync();

    Task<Car?> GetByIdAsync(int id);

    Task<List<Car>> GetByClientIdAsync(int clientId);

    Task<List<Car>> SearchByLicensePlateAsync(string searchText);

    Task AddAsync(Car car);

    Task UpdateAsync(Client client);

    Task DeleteAsync(int id);
}
