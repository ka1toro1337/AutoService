
using AutoService.Core.Models;
using AutoService.Core.Services.Implementations;
using AutoService.Tests.Fakes;

namespace AutoService.Tests.Services;

public class MasterServiceTests
{
    private readonly FakeMasterRepository _repository;
    private readonly MasterService _service;

    public MasterServiceTests()
    {
        _repository = new FakeMasterRepository();
        _service = new MasterService(_repository);
    }

    private static Master CreateValidMaster()
    {
        return new Master
        {
            LastName = "Иванов",
            FirstName = "Иван",
            Specialization = "Двигатели"
        };
    }

    [Fact]
    public async Task AddAsync_ValidMaster_AddsMaster()
    {
        var master = CreateValidMaster();

        await _service.AddAsync(master);

        var result = await _service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Иванов", result[0].LastName);
    }

    [Fact]
    public async Task AddAsync_EmptyLastName_ThrowsException()
    {
        var master = CreateValidMaster();
        master.LastName = " ";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(master));
    }

    [Fact]
    public async Task AddAsync_EmptyFirstName_ThrowsException()
    {
        var master = CreateValidMaster();
        master.FirstName = "";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(master));
    }

    [Fact]
    public async Task AddAsync_EmptySpecialization_ThrowsException()
    {
        var master = CreateValidMaster();
        master.Specialization = "";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(master));
    }

    [Fact]
    public async Task AddAsync_TrimsFields()
    {
        var master = CreateValidMaster();
        master.LastName = "  Иванов  ";

        await _service.AddAsync(master);

        Assert.Equal("Иванов", master.LastName);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingMaster_ThrowsException()
    {
        var master = CreateValidMaster();
        master.Id = 999;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateAsync(master));
    }

    [Fact]
    public async Task DeleteAsync_MasterWithRepairOrders_ThrowsException()
    {
        var master = CreateValidMaster();
        master.RepairOrders.Add(new RepairOrder());

        await _repository.AddAsync(master);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteAsync(master.Id));
    }

    [Fact]
    public async Task DeleteAsync_MasterWithoutRepairOrders_DeletesMaster()
    {
        var master = CreateValidMaster();

        await _repository.AddAsync(master);

        await _service.DeleteAsync(master.Id);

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
