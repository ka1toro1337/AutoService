
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;

namespace AutoService.Tests.Fakes;

public class FakeCarRepository : ICarRepository
{
    private readonly List<Car> _cars = [];

    public Task<List<Car>> GetAllAsync()
    {
        return Task.FromResult(_cars.ToList());
    }

    public Task<Car?> GetByIdAsync(int id)
    {
        return Task.FromResult(
            _cars.FirstOrDefault(x => x.Id == id));
    }

    public Task<List<Car>> GetByClientIdAsync(int clientId)
    {
        return Task.FromResult(
            _cars.Where(x => x.ClientId == clientId).ToList());
    }

    public Task<Car?> GetByLicensePlateAsync(string licensePlate)
    {
        return Task.FromResult(
            _cars.FirstOrDefault(x =>
                string.Equals(
                    x.LicensePlate,
                    licensePlate,
                    StringComparison.OrdinalIgnoreCase)));
    }

    public Task<List<Car>> SearchByLicensePlateAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return GetAllAsync();

        return Task.FromResult(
            _cars.Where(x =>
                x.LicensePlate.Contains(
                    searchTerm.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            .ToList());
    }

    public Task AddAsync(Car car)
    {
        car.Id = _cars.Count == 0 ? 1 : _cars.Max(x => x.Id) + 1;
        _cars.Add(car);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Car car)
    {
        var index = _cars.FindIndex(x => x.Id == car.Id);

        if (index >= 0)
            _cars[index] = car;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var car = _cars.FirstOrDefault(x => x.Id == id);

        if (car is not null)
            _cars.Remove(car);

        return Task.CompletedTask;
    }
}
