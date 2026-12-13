
using AutoService.Core.Enums;
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Core.Services.Implementations;
using AutoService.Core.Services.Interfaces;
using AutoService.Tests.Fakes;

namespace AutoService.Tests.Services;

public class RepairOrderServiceTests
{
    private readonly FakeRepairOrderRepository _orderRepository = new();

    private readonly FakeClientRepository _clientRepository = new();
    private readonly FakeCarRepository _carRepository = new();
    private readonly FakeMasterRepository _masterRepository = new();
    private readonly FakeServiceRepository _serviceRepository = new();

    private readonly IRepairOrderService _service;

    private readonly Client _client;
    private readonly Car _car;
    private readonly Master _master;
    private readonly Service _repairService;

    public RepairOrderServiceTests()
    {
        _client = new Client
        {
            Id = 1,
            LastName = "Иванов",
            FirstName = "Иван",
            Phone = "+79991234567"
        };

        _car = new Car
        {
            Id = 1,
            Brand = "Toyota",
            Model = "Camry",
            Year = 2020,
            LicensePlate = "А123БВ",
            ClientId = 1
        };

        _master = new Master
        {
            Id = 1,
            LastName = "Петров",
            FirstName = "Пётр",
            Specialization = "Двигатели"
        };

        _repairService = new Service
        {
            Id = 1,
            Name = "Замена масла",
            Price = 1500m
        };

        _clientRepository.Items.Add(_client);
        _carRepository.Items.Add(_car);
        _masterRepository.Items.Add(_master);
        _serviceRepository.Items.Add(_repairService);

        _service = new RepairOrderService(
            _orderRepository,
            _clientRepository,
            _carRepository,
            _masterRepository,
            _serviceRepository);
    }

    // --------------------------------------------------
    // ADD
    // --------------------------------------------------

    [Fact]
    public async Task AddAsync_ValidOrder_AddsOrder()
    {
        var order = CreateOrder();

        await _service.AddAsync(order);

        var result = await _orderRepository.GetByIdAsync(order.Id);

        Assert.NotNull(result);
        Assert.Equal("Проверка двигателя", result.FaultDescription);
        Assert.Equal(OrderStatus.New, result.Status);
    }

    [Fact]
    public async Task AddAsync_ValidOrder_SavesCurrentServicePrice()
    {
        var order = CreateOrder();
        order.OrderServices.Add(CreateOrderService());

        await _service.AddAsync(order);

        Assert.Equal(1500m, order.OrderServices.First().PriceAtCreation);
    }

    [Fact]
    public async Task AddAsync_CarBelongsToAnotherClient_ThrowsException()
    {
        var anotherClient = new Client
        {
            Id = 2,
            LastName = "Сидоров",
            FirstName = "Сидор",
            Phone = "+79991234568"
        };

        _clientRepository.Items.Add(anotherClient);

        var order = CreateOrder();
        order.ClientId = anotherClient.Id;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddAsync(order));
    }

    [Fact]
    public async Task AddAsync_NonexistentClient_ThrowsException()
    {
        var order = CreateOrder();
        order.ClientId = 999;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddAsync(order));
    }

    [Fact]
    public async Task AddAsync_EmptyFaultDescription_ThrowsException()
    {
        var order = CreateOrder();
        order.FaultDescription = " ";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(order));
    }

    [Fact]
    public async Task AddAsync_ZeroQuantity_ThrowsException()
    {
        var order = CreateOrder();

        order.OrderServices.Add(new OrderService
        {
            ServiceId = 1,
            Quantity = 0
        });

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(order));
    }

    [Fact]
    public async Task AddAsync_DuplicateServices_ThrowsException()
    {
        var order = CreateOrder();

        order.OrderServices.Add(CreateOrderService());
        order.OrderServices.Add(CreateOrderService());

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(order));
    }

    [Fact]
    public async Task AddAsync_NonexistentService_ThrowsException()
    {
        var order = CreateOrder();

        order.OrderServices.Add(new OrderService
        {
            ServiceId = 999,
            Quantity = 1
        });

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AddAsync(order));
    }

    [Fact]
    public async Task AddAsync_NonNewStatus_ThrowsException()
    {
        var order = CreateOrder();
        order.Status = OrderStatus.InProgress;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(order));
    }

    // --------------------------------------------------
    // UPDATE
    // --------------------------------------------------

    [Fact]
    public async Task UpdateAsync_NonexistentOrder_ThrowsException()
    {
        var order = CreateOrder();
        order.Id = 999;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateAsync(order));
    }

    [Fact]
    public async Task UpdateAsync_ExistingService_PreservesHistoricalPrice()
    {
        var order = CreateOrder();
        order.OrderServices.Add(CreateOrderService());

        await _service.AddAsync(order);

        // Цена в прайс-листе изменилась.
        _repairService.Price = 2000m;

        var savedOrder = await _service.GetByIdAsync(order.Id);

        Assert.NotNull(savedOrder);

        await _service.UpdateAsync(savedOrder);

        var updatedOrder = await _service.GetByIdAsync(order.Id);

        Assert.NotNull(updatedOrder);

        Assert.Equal(
            1500m,
            updatedOrder.OrderServices.First().PriceAtCreation);
    }

    [Fact]
    public async Task UpdateAsync_ChangedStatus_ThrowsException()
    {
        var order = CreateOrder();

        await _service.AddAsync(order);

        order.Status = OrderStatus.InProgress;
        order.MasterId = _master.Id;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.UpdateAsync(order));
    }

    // --------------------------------------------------
    // CHANGE STATUS
    // --------------------------------------------------

    [Fact]
    public async Task ChangeStatusAsync_WithoutMaster_ThrowsException()
    {
        var order = CreateOrder();

        await _service.AddAsync(order);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ChangeStatusAsync(
                order.Id,
                OrderStatus.InProgress));
    }

    [Fact]
    public async Task ChangeStatusAsync_SkippingStatus_ThrowsException()
    {
        var order = CreateOrder();
        order.MasterId = _master.Id;

        await _service.AddAsync(order);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ChangeStatusAsync(
                order.Id,
                OrderStatus.Completed));
    }

    [Fact]
    public async Task ChangeStatusAsync_CompletedWithoutServices_ThrowsException()
    {
        var order = CreateOrder();
        order.MasterId = _master.Id;

        await _service.AddAsync(order);

        await _service.ChangeStatusAsync(
            order.Id,
            OrderStatus.InProgress);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ChangeStatusAsync(
                order.Id,
                OrderStatus.Completed));
    }

    [Fact]
    public async Task ChangeStatusAsync_ValidTransitions_ChangesStatus()
    {
        var order = CreateOrder();
        order.MasterId = _master.Id;
        order.OrderServices.Add(CreateOrderService());

        await _service.AddAsync(order);

        await _service.ChangeStatusAsync(
            order.Id,
            OrderStatus.InProgress);

        await _service.ChangeStatusAsync(
            order.Id,
            OrderStatus.Completed);

        await _service.ChangeStatusAsync(
            order.Id,
            OrderStatus.Issued);

        var result = await _service.GetByIdAsync(order.Id);

        Assert.NotNull(result);
        Assert.Equal(OrderStatus.Issued, result.Status);
    }

    // --------------------------------------------------
    // DELETE
    // --------------------------------------------------

    [Fact]
    public async Task DeleteAsync_NewOrder_DeletesOrder()
    {
        var order = CreateOrder();

        await _service.AddAsync(order);
        await _service.DeleteAsync(order.Id);

        var result = await _service.GetByIdAsync(order.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_OrderInProgress_ThrowsException()
    {
        var order = CreateOrder();
        order.MasterId = _master.Id;

        await _service.AddAsync(order);

        await _service.ChangeStatusAsync(
            order.Id,
            OrderStatus.InProgress);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteAsync(order.Id));
    }

    // --------------------------------------------------
    // HELPERS
    // --------------------------------------------------

    private RepairOrder CreateOrder()
    {
        return new RepairOrder
        {
            DateReceived = DateTime.Now,
            FaultDescription = "Проверка двигателя",
            Status = OrderStatus.New,
            ClientId = _client.Id,
            CarId = _car.Id,
            Client = _client,
            Car = _car,
            OrderServices = new List<OrderService>()
        };
    }

    private static OrderService CreateOrderService()
    {
        return new OrderService
        {
            ServiceId = 1,
            Quantity = 1
        };
    }

    // --------------------------------------------------
    // FAKE REPOSITORIES
    // --------------------------------------------------

    private class FakeClientRepository : IClientRepository
    {
        public List<Client> Items { get; } = new();

        public Task<List<Client>> GetAllAsync()
            => Task.FromResult(Items.ToList());

        public Task<Client?> GetByIdAsync(int id)
            => Task.FromResult(Items.FirstOrDefault(x => x.Id == id));

        public Task<List<Client>> SearchAsync(string searchText)
            => Task.FromResult(Items
                .Where(x => x.LastName.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase))
                .ToList());

        public Task AddAsync(Client client)
        {
            Items.Add(client);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Client client)
            => Task.CompletedTask;

        public Task DeleteAsync(int id)
        {
            Items.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }
    }

    private class FakeCarRepository : ICarRepository
    {
        public List<Car> Items { get; } = new();

        public Task<List<Car>> GetAllAsync()
            => Task.FromResult(Items.ToList());

        public Task<Car?> GetByIdAsync(int id)
            => Task.FromResult(Items.FirstOrDefault(x => x.Id == id));

        public Task<List<Car>> GetByClientIdAsync(int clientId)
            => Task.FromResult(Items
                .Where(x => x.ClientId == clientId)
                .ToList());

        public Task<List<Car>> SearchByLicensePlateAsync(string searchText)
            => Task.FromResult(Items
                .Where(x => x.LicensePlate.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase))
                .ToList());

        public Task AddAsync(Car car)
        {
            Items.Add(car);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Car car)
            => Task.CompletedTask;

        public Task DeleteAsync(int id)
        {
            Items.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }
    }

    private class FakeMasterRepository : IMasterRepository
    {
        public List<Master> Items { get; } = new();

        public Task<List<Master>> GetAllAsync()
            => Task.FromResult(Items.ToList());

        public Task<Master?> GetByIdAsync(int id)
            => Task.FromResult(Items.FirstOrDefault(x => x.Id == id));

        public Task AddAsync(Master master)
        {
            Items.Add(master);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Master master)
            => Task.CompletedTask;

        public Task DeleteAsync(int id)
        {
            Items.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }
    }

    private class FakeServiceRepository : IServiceRepository
    {
        public List<Service> Items { get; } = new();

        public Task<List<Service>> GetAllAsync()
            => Task.FromResult(Items.ToList());

        public Task<Service?> GetByIdAsync(int id)
            => Task.FromResult(Items.FirstOrDefault(x => x.Id == id));

        public Task AddAsync(Service service)
        {
            Items.Add(service);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Service service)
            => Task.CompletedTask;

        public Task DeleteAsync(int id)
        {
            Items.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }
    }
}
