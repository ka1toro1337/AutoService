
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Core.Services.Interfaces;

namespace AutoService.Core.Services.Implementations;

public class CarService : ICarService
{
    private readonly ICarRepository _carRepository;
    private readonly IClientRepository _clientRepository;

    public CarService(
        ICarRepository carRepository,
        IClientRepository clientRepository)
    {
        _carRepository = carRepository;
        _clientRepository = clientRepository;
    }

    public Task<List<Car>> GetAllAsync()
    {
        return _carRepository.GetAllAsync();
    }

    public async Task<Car?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Некорректный идентификатор автомобиля.");

        return await _carRepository.GetByIdAsync(id);
    }

    public async Task<List<Car>> GetByClientIdAsync(int clientId)
    {
        if (clientId <= 0)
            throw new ArgumentException("Некорректный идентификатор клиента.");

        return await _carRepository.GetByClientIdAsync(clientId);
    }

    public async Task<Car?> GetByLicensePlateAsync(string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
            throw new ArgumentException("Государственный номер обязателен.");

        string normalizedLicensePlate = licensePlate.Trim();

        var cars = await _carRepository.SearchByLicensePlateAsync(
            normalizedLicensePlate);

        return cars.FirstOrDefault(x =>
            x.LicensePlate.Equals(
                normalizedLicensePlate,
                StringComparison.OrdinalIgnoreCase));
    }

    public async Task<List<Car>> SearchByLicensePlateAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await _carRepository.GetAllAsync();

        return await _carRepository.SearchByLicensePlateAsync(searchTerm.Trim());
    }

    public async Task AddAsync(Car car)
    {
        ArgumentNullException.ThrowIfNull(car);

        await ValidateCarAsync(car);

        await _carRepository.AddAsync(car);
    }

    public async Task UpdateAsync(Car car)
    {
        ArgumentNullException.ThrowIfNull(car);

        if (car.Id <= 0)
            throw new ArgumentException("Некорректный идентификатор автомобиля.");

        var existingCar = await _carRepository.GetByIdAsync(car.Id);

        if (existingCar is null)
            throw new InvalidOperationException("Автомобиль не найден.");

        await ValidateCarAsync(car);

        await _carRepository.UpdateAsync(car);
    }

    public async Task DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Некорректный идентификатор автомобиля.");

        var car = await _carRepository.GetByIdAsync(id);

        if (car is null)
            throw new InvalidOperationException("Автомобиль не найден.");

        if (car.RepairOrders.Count > 0)
            throw new InvalidOperationException(
                "Нельзя удалить автомобиль, который используется в заявках.");

        await _carRepository.DeleteAsync(id);
    }

    private async Task ValidateCarAsync(Car car)
    {
        if (string.IsNullOrWhiteSpace(car.Brand))
            throw new ArgumentException("Марка автомобиля обязательна.");

        if (string.IsNullOrWhiteSpace(car.Model))
            throw new ArgumentException("Модель автомобиля обязательна.");

        if (string.IsNullOrWhiteSpace(car.LicensePlate))
            throw new ArgumentException("Государственный номер обязателен.");

        if (car.Year < 1950 || car.Year > DateTime.Now.Year)
            throw new ArgumentException(
                $"Год выпуска должен быть от 1950 до {DateTime.Now.Year}.");

        if (car.ClientId <= 0)
            throw new ArgumentException("Необходимо выбрать владельца автомобиля.");

        var client = await _clientRepository.GetByIdAsync(car.ClientId);

        if (client is null)
            throw new InvalidOperationException("Указанный клиент не найден.");

        string normalizedLicensePlate = car.LicensePlate.Trim();

        var matchingCars = await _carRepository.SearchByLicensePlateAsync(
            normalizedLicensePlate);

        bool duplicateExists = matchingCars.Any(x =>
            x.LicensePlate.Equals(
                normalizedLicensePlate,
                StringComparison.OrdinalIgnoreCase)
            && x.Id != car.Id);

        if (duplicateExists)
            throw new InvalidOperationException(
                "Автомобиль с таким государственным номером уже существует.");
    }
}
