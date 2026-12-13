
using AutoService.Core.Models;
using AutoService.Core.Services.Implementations;
using AutoService.Tests.Fakes;

namespace AutoService.Tests.Services;

public class CarServiceTests
{
    private readonly FakeCarRepository _carRepository;
    private readonly FakeClientRepository _clientRepository;
    private readonly CarService _service;

    public CarServiceTests()
    {
        _carRepository = new FakeCarRepository();
        _clientRepository = new FakeClientRepository();

        _service = new CarService(
            _carRepository,
            _clientRepository);
    }

    [Fact]
    public async Task AddAsync_ValidCar_AddsCar()
    {
        var client = CreateValidClient();
        await _clientRepository.AddAsync(client);

        var car = CreateValidCar(client.Id);

        await _service.AddAsync(car);

        var cars = await _service.GetAllAsync();

        Assert.Single(cars);
        Assert.Equal("Toyota", cars[0].Brand);
    }

    [Fact]
    public async Task AddAsync_EmptyBrand_ThrowsArgumentException()
    {
        var client = CreateValidClient();
        await _clientRepository.AddAsync(client);

        var car = CreateValidCar(client.Id);
        car.Brand = "";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(car));
    }

    [Fact]
    public async Task AddAsync_EmptyModel_ThrowsArgumentException()
    {
        var client = CreateValidClient();
        await _clientRepository.AddAsync(client);

        var car = CreateValidCar(client.Id);
        car.Model = "";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(car));
    }

    [Fact]
    public async Task AddAsync_InvalidYear_ThrowsArgumentException()
    {
        var client = CreateValidClient();
        await _clientRepository.AddAsync(client);

        var car = CreateValidCar(client.Id);
        car.Year = 1940;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(car));
    }

    [Fact]
    public async Task AddAsync_FutureYear_ThrowsArgumentException()
    {
        var client = CreateValidClient();
        await _clientRepository.AddAsync(client);

        var car = CreateValidCar(client.Id);
        car.Year = DateTime.Now.Year + 1;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(car));
    }

    [Fact]
    public async Task AddAsync_NonexistentClient_ThrowsInvalidOperationException()
    {
        var car = CreateValidCar(999);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddAsync(car));
    }

    [Fact]
    public async Task AddAsync_DuplicateLicensePlate_ThrowsInvalidOperationException()
    {
        var client = CreateValidClient();
        await _clientRepository.AddAsync(client);

        var firstCar = CreateValidCar(client.Id);
        await _service.AddAsync(firstCar);

        var secondCar = CreateValidCar(client.Id);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddAsync(secondCar));
    }

    [Fact]
    public async Task DeleteAsync_CarWithRepairOrders_ThrowsInvalidOperationException()
    {
        var client = CreateValidClient();
        await _clientRepository.AddAsync(client);

        var car = CreateValidCar(client.Id);
        car.RepairOrders.Add(new RepairOrder());

        await _service.AddAsync(car);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteAsync(car.Id));
    }

    [Fact]
    public async Task DeleteAsync_CarWithoutRepairOrders_DeletesCar()
    {
        var client = CreateValidClient();
        await _clientRepository.AddAsync(client);

        var car = CreateValidCar(client.Id);
        await _service.AddAsync(car);

        await _service.DeleteAsync(car.Id);

        var cars = await _service.GetAllAsync();

        Assert.Empty(cars);
    }

    [Fact]
    public async Task GetByIdAsync_InvalidId_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetByIdAsync(0));
    }

    private static Client CreateValidClient()
    {
        return new Client
        {
            LastName = "Иванов",
            FirstName = "Иван",
            Phone = "+7 (999) 123-45-67"
        };
    }

    private static Car CreateValidCar(int clientId)
    {
        return new Car
        {
            Brand = "Toyota",
            Model = "Camry",
            Year = 2020,
            LicensePlate = "A123BC",
            ClientId = clientId
        };
    }
}
