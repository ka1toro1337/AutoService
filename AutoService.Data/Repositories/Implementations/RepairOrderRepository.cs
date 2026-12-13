
using AutoService.Core.Enums;
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Repositories.Implementations;

public class RepairOrderRepository : IRepairOrderRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public RepairOrderRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<RepairOrder>> GetAllAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await GetOrdersWithDetails(context)
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task<RepairOrder?> GetByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await GetOrdersWithDetails(context)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<RepairOrder>> GetByStatusAsync(OrderStatus status)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await GetOrdersWithDetails(context)
            .Where(x => x.Status == status)
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task<List<RepairOrder>> GetByPeriodAsync(
        DateTime startDate,
        DateTime endDate)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        DateTime exclusiveEndDate = endDate.Date.AddDays(1);

        return await GetOrdersWithDetails(context)
            .Where(x =>
                x.DateReceived >= startDate.Date &&
                x.DateReceived < exclusiveEndDate)
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task<List<RepairOrder>> SearchAsync(string searchTerm)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await GetOrdersWithDetails(context)
                .OrderByDescending(x => x.DateReceived)
                .ToListAsync();
        }

        searchTerm = searchTerm.Trim();

        return await GetOrdersWithDetails(context)
            .Where(x =>
                x.Car.LicensePlate.Contains(searchTerm) ||
                x.Client.LastName.Contains(searchTerm))
            .OrderByDescending(x => x.DateReceived)
            .ToListAsync();
    }

    public async Task AddAsync(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        await using var context = await _contextFactory.CreateDbContextAsync();

        // Создаём новый объект заявки, чтобы случайно не добавить
        // повторно связанные Client, Car, Master и Service.
        var newOrder = new RepairOrder
        {
            DateReceived = order.DateReceived,
            FaultDescription = order.FaultDescription,
            Status = order.Status,

            ClientId = order.ClientId,
            CarId = order.CarId,
            MasterId = order.MasterId,

            Client = null!,
            Car = null!,
            Master = null,

            OrderServices = order.OrderServices
                .Select(x => new OrderService
                {
                    ServiceId = x.ServiceId,
                    Quantity = x.Quantity,
                    PriceAtCreation = x.PriceAtCreation,
                    Service = null!
                })
                .ToList()
        };

        await context.RepairOrders.AddAsync(newOrder);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        await using var context = await _contextFactory.CreateDbContextAsync();

        // Загружаем существующую заявку вместе с её позициями.
        var existingOrder = await context.RepairOrders
            .Include(x => x.OrderServices)
            .FirstOrDefaultAsync(x => x.Id == order.Id);

        if (existingOrder is null)
            throw new InvalidOperationException("Заявка не найдена.");

        // Обновляем основные поля.
        existingOrder.DateReceived = order.DateReceived;
        existingOrder.FaultDescription = order.FaultDescription;
        existingOrder.Status = order.Status;

        existingOrder.ClientId = order.ClientId;
        existingOrder.CarId = order.CarId;
        existingOrder.MasterId = order.MasterId;

        // Проверяем, что в заявке нет повторяющихся услуг.
        var incomingServices = order.OrderServices.ToList();

        if (incomingServices
            .GroupBy(x => x.ServiceId)
            .Any(group => group.Count() > 1))
        {
            throw new InvalidOperationException(
                "Одна и та же услуга не может быть добавлена в заявку несколько раз.");
        }

        // Удаляем позиции, которых больше нет в заявке.
        var incomingServiceIds = incomingServices
            .Select(x => x.ServiceId)
            .ToHashSet();

        var servicesToRemove = existingOrder.OrderServices
            .Where(x => !incomingServiceIds.Contains(x.ServiceId))
            .ToList();

        context.OrderServices.RemoveRange(servicesToRemove);

        // Обновляем существующие позиции и добавляем новые.
        foreach (var incomingService in incomingServices)
        {
            var existingService = existingOrder.OrderServices
                .FirstOrDefault(x => x.ServiceId == incomingService.ServiceId);

            if (existingService is not null)
            {
                // Сохраняем историческую цену!
                // Изменяем только количество.
                existingService.Quantity = incomingService.Quantity;
            }
            else
            {
                // Для новой позиции сохраняем цену,
                // переданную бизнес-сервисом.
                existingOrder.OrderServices.Add(new OrderService
                {
                    ServiceId = incomingService.ServiceId,
                    Quantity = incomingService.Quantity,
                    PriceAtCreation = incomingService.PriceAtCreation,
                    Service = null!
                });
            }
        }

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var order = await context.RepairOrders.FindAsync(id);

        if (order is null)
            return;

        context.RepairOrders.Remove(order);
        await context.SaveChangesAsync();
    }

    private static IQueryable<RepairOrder> GetOrdersWithDetails(
        AppDbContext context)
    {
        return context.RepairOrders
            .AsNoTracking()
            .Include(x => x.Client)
            .Include(x => x.Car)
            .Include(x => x.Master)
            .Include(x => x.OrderServices)
                .ThenInclude(x => x.Service);
    }
}
