
using AutoService.Core.Models;

namespace AutoService.Core.Services.Interfaces;

public interface ICarService
{
    Task<List<Car>> GetAllAsync();

    Task<Car?> GetByIdAsync(int id);

    Task<List<Car>> GetByClientIdAsync(int clientId);

    Task<Car?> GetByLicensePlateAsync(string licensePlate);

    Task<List<Car>> SearchByLicensePlateAsync(string searchTerm);

    Task AddAsync(Car car);

    Task UpdateAsync(Car car);

    Task DeleteAsync(int id);
}
