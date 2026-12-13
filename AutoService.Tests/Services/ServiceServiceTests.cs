
using AutoService.Core.Models;
using AutoService.Core.Services.Implementations;
using AutoService.Tests.Fakes;

namespace AutoService.Tests.Services;

public class ServiceServiceTests
{
    private readonly FakeServiceRepository _repository;
    private readonly ServiceService _service;

    public ServiceServiceTests()
    {
        _repository = new FakeServiceRepository();
        _service = new ServiceService(_repository);
    }

    private static Service CreateValidService()
    {
        return new Service
        {
            Name = "Замена масла",
            Price = 1500m
        };
    }

    [Fact]
    public async Task AddAsync_ValidService_AddsService()
    {
        var service = CreateValidService();

        await _service.AddAsync(service);

        var result = await _service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Замена масла", result[0].Name);
        Assert.Equal(1500m, result[0].Price);
    }

    [Fact]
    public async Task AddAsync_EmptyName_ThrowsException()
    {
        var service = CreateValidService();
        service.Name = " ";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(service));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public async Task AddAsync_InvalidPrice_ThrowsException(decimal price)
    {
        var service = CreateValidService();
        service.Price = price;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(service));
    }

    [Fact]
    public async Task AddAsync_VerySmallPrice_ThrowsException()
    {
        var service = CreateValidService();
        service.Price = 0.001m;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(service));
    }

    [Fact]
    public async Task AddAsync_TrimsName()
    {
        var service = CreateValidService();
        service.Name = "  Замена масла  ";

        await _service.AddAsync(service);

        Assert.Equal("Замена масла", service.Name);
    }

    [Fact]
    public async Task AddAsync_RoundsPriceToTwoDecimalPlaces()
    {
        var service = CreateValidService();
        service.Price = 1500.456m;

        await _service.AddAsync(service);

        Assert.Equal(1500.46m, service.Price);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingService_ThrowsException()
    {
        var service = CreateValidService();
        service.Id = 999;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateAsync(service));
    }

    [Fact]
    public async Task DeleteAsync_ServiceWithOrderServices_ThrowsException()
    {
        var service = CreateValidService();
        service.OrderServices.Add(new OrderService());

        await _repository.AddAsync(service);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteAsync(service.Id));
    }

    [Fact]
    public async Task DeleteAsync_ServiceWithoutOrderServices_DeletesService()
    {
        var service = CreateValidService();

        await _repository.AddAsync(service);

        await _service.DeleteAsync(service.Id);

        var result = await _service.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_InvalidId_ThrowsException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetByIdAsync(0));
    }
}
