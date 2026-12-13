
using AutoService.Core.Models;
using AutoService.Core.Services.Implementations;
using AutoService.Tests.Fakes;

namespace AutoService.Tests.Services;

public class ClientServiceTests
{
    private readonly FakeClientRepository _repository;
    private readonly ClientService _service;

    public ClientServiceTests()
    {
        _repository = new FakeClientRepository();
        _service = new ClientService(_repository);
    }

    [Fact]
    public async Task AddAsync_ValidClient_AddsClient()
    {
        // Arrange
        var client = CreateValidClient();

        // Act
        await _service.AddAsync(client);

        // Assert
        var clients = await _service.GetAllAsync();

        Assert.Single(clients);
        Assert.Equal("Иванов", clients[0].LastName);
    }

    [Fact]
    public async Task AddAsync_EmptyLastName_ThrowsArgumentException()
    {
        // Arrange
        var client = CreateValidClient();
        client.LastName = " ";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(client));
    }

    [Fact]
    public async Task AddAsync_EmptyFirstName_ThrowsArgumentException()
    {
        var client = CreateValidClient();
        client.FirstName = "";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(client));
    }

    [Fact]
    public async Task AddAsync_InvalidPhoneCharacters_ThrowsArgumentException()
    {
        var client = CreateValidClient();
        client.Phone = "1234567890abc";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(client));
    }

    [Fact]
    public async Task AddAsync_ShortPhone_ThrowsArgumentException()
    {
        var client = CreateValidClient();
        client.Phone = "+7 (999) 123-45";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(client));
    }

    [Fact]
    public async Task DeleteAsync_ClientWithCars_ThrowsInvalidOperationException()
    {
        // Arrange
        var client = CreateValidClient();

        client.Cars.Add(new Car
        {
            Brand = "Toyota",
            Model = "Camry",
            Year = 2020,
            LicensePlate = "A123BC"
        });

        await _service.AddAsync(client);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteAsync(client.Id));
    }

    [Fact]
    public async Task DeleteAsync_ClientWithRepairOrders_ThrowsInvalidOperationException()
    {
        // Arrange
        var client = CreateValidClient();

        client.RepairOrders.Add(new RepairOrder());

        await _service.AddAsync(client);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteAsync(client.Id));
    }

    [Fact]
    public async Task DeleteAsync_ClientWithoutDependencies_DeletesClient()
    {
        // Arrange
        var client = CreateValidClient();
        await _service.AddAsync(client);

        // Act
        await _service.DeleteAsync(client.Id);

        // Assert
        var clients = await _service.GetAllAsync();

        Assert.Empty(clients);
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
            Patronymic = "Иванович",
            Phone = "+7 (999) 123-45-67"
        };
    }
}
