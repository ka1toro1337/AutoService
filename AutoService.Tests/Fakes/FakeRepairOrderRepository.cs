
using AutoService.Core.Enums;
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;

namespace AutoService.Tests.Fakes;

public class FakeRepairOrderRepository : IRepairOrderRepository
{
    private readonly List<RepairOrder> _orders = new();

    private int _nextId = 1;
    private int _nextOrderServiceId = 1;

    public Task<List<RepairOrder>> GetAllAsync()
    {
        return Task.FromResult(
            _orders.OrderByDescending(x => x.DateReceived).ToList());
    }


    public Task<RepairOrder?> GetByIdAsync(int id)
    {
        var order = _orders.FirstOrDefault(x => x.Id == id);

        return Task.FromResult(order is null ? null : Clone(order));
    }


    public Task<List<RepairOrder>> GetByStatusAsync(OrderStatus status)
    {
        var result = _orders
            .Where(x => x.Status == status)
            .OrderByDescending(x => x.DateReceived)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<List<RepairOrder>> GetByPeriodAsync(
        DateTime startDate,
        DateTime endDate)
    {
        var result = _orders
            .Where(x =>
                x.DateReceived >= startDate.Date &&
                x.DateReceived < endDate.Date.AddDays(1))
            .OrderByDescending(x => x.DateReceived)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<List<RepairOrder>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return GetAllAsync();

        searchTerm = searchTerm.Trim();

        var result = _orders
            .Where(x =>
                (x.Car?.LicensePlate.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase) ?? false) ||
                (x.Client?.LastName.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase) ?? false))
            .OrderByDescending(x => x.DateReceived)
            .ToList();

        return Task.FromResult(result);
    }

    public Task AddAsync(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        order.Id = _nextId++;

        foreach (var item in order.OrderServices)
        {
            item.Id = _nextOrderServiceId++;
            item.RepairOrderId = order.Id;
            item.RepairOrder = order;
        }

        _orders.Add(Clone(order));

        return Task.CompletedTask;
    }

    public Task UpdateAsync(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        var existingOrder = _orders.FirstOrDefault(x => x.Id == order.Id);

        if (existingOrder is null)
            throw new InvalidOperationException("Заявка не найдена.");

        existingOrder.DateReceived = order.DateReceived;
        existingOrder.FaultDescription = order.FaultDescription;
        existingOrder.Status = order.Status;
        existingOrder.ClientId = order.ClientId;
        existingOrder.CarId = order.CarId;
        existingOrder.MasterId = order.MasterId;

        var incomingServices = order.OrderServices.ToList();

        var incomingServiceIds = incomingServices
            .Select(x => x.ServiceId)
            .ToHashSet();

        existingOrder.OrderServices = existingOrder.OrderServices
            .Where(x => incomingServiceIds.Contains(x.ServiceId))
            .ToList();

        foreach (var incoming in incomingServices)
        {
            var existing = existingOrder.OrderServices
                .FirstOrDefault(x => x.ServiceId == incoming.ServiceId);

            if (existing is not null)
            {
                // Сохраняем историческую цену существующей позиции.
                existing.Quantity = incoming.Quantity;
            }
            else
            {
                var newItem = new OrderService
                {
                    Id = _nextOrderServiceId++,
                    RepairOrderId = order.Id,
                    ServiceId = incoming.ServiceId,
                    Quantity = incoming.Quantity,
                    PriceAtCreation = incoming.PriceAtCreation,
                    RepairOrder = existingOrder,
                    Service = incoming.Service
                };

                existingOrder.OrderServices.Add(newItem);
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var order = _orders.FirstOrDefault(x => x.Id == id);

        if (order is not null)
            _orders.Remove(order);

        return Task.CompletedTask;
    }


    private static RepairOrder Clone(RepairOrder order)
    {
        return new RepairOrder
        {
            Id = order.Id,
            DateReceived = order.DateReceived,
            FaultDescription = order.FaultDescription,
            Status = order.Status,

            ClientId = order.ClientId,
            Client = order.Client,

            CarId = order.CarId,
            Car = order.Car,

            MasterId = order.MasterId,
            Master = order.Master,

            OrderServices = order.OrderServices
                .Select(x => new OrderService
                {
                    Id = x.Id,
                    RepairOrderId = x.RepairOrderId,
                    ServiceId = x.ServiceId,
                    Quantity = x.Quantity,
                    PriceAtCreation = x.PriceAtCreation,
                    Service = x.Service
                })
                .ToList()
        };
    }

}
