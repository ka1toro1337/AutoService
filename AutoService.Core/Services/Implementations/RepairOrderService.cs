
using AutoService.Core.Enums;
using AutoService.Core.Models;
using AutoService.Core.Repositories.Interfaces;
using AutoService.Core.Services.Interfaces;

namespace AutoService.Core.Services.Implementations;

public class RepairOrderService : IRepairOrderService
{
    private readonly IRepairOrderRepository _orderRepository;
    private readonly IClientRepository _clientRepository;
    private readonly ICarRepository _carRepository;
    private readonly IMasterRepository _masterRepository;
    private readonly IServiceRepository _serviceRepository;

    public RepairOrderService(
        IRepairOrderRepository orderRepository,
        IClientRepository clientRepository,
        ICarRepository carRepository,
        IMasterRepository masterRepository,
        IServiceRepository serviceRepository)
    {
        _orderRepository = orderRepository;
        _clientRepository = clientRepository;
        _carRepository = carRepository;
        _masterRepository = masterRepository;
        _serviceRepository = serviceRepository;
    }

    public Task<List<RepairOrder>> GetAllAsync()
    {
        return _orderRepository.GetAllAsync();
    }

    public async Task<RepairOrder?> GetByIdAsync(int id)
    {
        ValidateId(id);

        return await _orderRepository.GetByIdAsync(id);
    }

    public async Task<List<RepairOrder>> GetByStatusAsync(OrderStatus status)
    {
        ValidateStatus(status);

        return await _orderRepository.GetByStatusAsync(status);
    }

    public async Task<List<RepairOrder>> GetByPeriodAsync(
        DateTime startDate,
        DateTime endDate)
    {
        if (startDate.Date > endDate.Date)
            throw new ArgumentException(
                "Начальная дата не может быть позже конечной.");

        return await _orderRepository.GetByPeriodAsync(startDate, endDate);
    }

    public Task<List<RepairOrder>> SearchAsync(string searchText)
    {
        return _orderRepository.SearchAsync(searchText);
    }

    public async Task AddAsync(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (order.Id != 0)
            throw new ArgumentException(
                "Новая заявка не должна иметь идентификатор.");

        if (order.Status != OrderStatus.New)
            throw new ArgumentException(
                "Новая заявка должна иметь статус «Новая».");

        await ValidateOrderAsync(order);

        // Для каждой услуги получаем актуальную цену из прайс-листа.
        await SetCurrentPricesAsync(order);

        await _orderRepository.AddAsync(order);
    }

    public async Task UpdateAsync(RepairOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        ValidateId(order.Id);

        var existingOrder = await _orderRepository.GetByIdAsync(order.Id);

        if (existingOrder is null)
            throw new InvalidOperationException("Заявка не найдена.");

        // Статус изменяется только через ChangeStatusAsync.
        if (order.Status != existingOrder.Status)
            throw new InvalidOperationException(
                "Для изменения статуса используйте ChangeStatusAsync.");

        await ValidateOrderAsync(order);
        ValidateRequirementsForCurrentStatus(order);

        // Для новых позиций устанавливается актуальная цена.
        // Репозиторий сохранит исторические цены существующих позиций.
        await SetPricesForNewServicesAsync(order, existingOrder);

        await _orderRepository.UpdateAsync(order);
    }

    public async Task ChangeStatusAsync(
        int orderId,
        OrderStatus newStatus)
    {
        ValidateId(orderId);
        ValidateStatus(newStatus);

        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order is null)
            throw new InvalidOperationException("Заявка не найдена.");

        int expectedNextStatus = (int)order.Status + 1;

        if ((int)newStatus != expectedNextStatus)
            throw new InvalidOperationException(
                "Нельзя пропускать этапы или возвращать заявку на предыдущий статус.");

        // Проверяем условия перехода.
        if (newStatus == OrderStatus.InProgress)
        {
            if (order.MasterId is null)
                throw new InvalidOperationException(
                    "Для начала работы необходимо назначить мастера.");

            await ValidateMasterAsync(order.MasterId.Value);
        }

        if (newStatus == OrderStatus.Completed)
        {
            if (order.OrderServices.Count == 0)
                throw new InvalidOperationException(
                    "Для выполнения заявки необходимо добавить хотя бы одну услугу.");
        }

        order.Status = newStatus;

        await _orderRepository.UpdateAsync(order);
    }

    public async Task DeleteAsync(int id)
    {
        ValidateId(id);

        var order = await _orderRepository.GetByIdAsync(id);

        if (order is null)
            throw new InvalidOperationException("Заявка не найдена.");

        if (order.Status != OrderStatus.New)
            throw new InvalidOperationException(
                "Удалять можно только новые заявки.");

        await _orderRepository.DeleteAsync(id);
    }

    private async Task ValidateOrderAsync(RepairOrder order)
    {
        if (string.IsNullOrWhiteSpace(order.FaultDescription))
            throw new ArgumentException(
                "Описание неисправности обязательно.");

        if (order.FaultDescription.Length > 2000)
            throw new ArgumentException(
                "Описание неисправности не должно превышать 2000 символов.");

        order.FaultDescription = order.FaultDescription.Trim();

        if (order.ClientId <= 0)
            throw new ArgumentException("Необходимо выбрать клиента.");

        if (order.CarId <= 0)
            throw new ArgumentException("Необходимо выбрать автомобиль.");

        var client = await _clientRepository.GetByIdAsync(order.ClientId);

        if (client is null)
            throw new InvalidOperationException("Выбранный клиент не найден.");

        var car = await _carRepository.GetByIdAsync(order.CarId);

        if (car is null)
            throw new InvalidOperationException("Выбранный автомобиль не найден.");

        if (car.ClientId != order.ClientId)
            throw new InvalidOperationException(
                "Выбранный автомобиль не принадлежит указанному клиенту.");

        if (order.MasterId.HasValue)
            await ValidateMasterAsync(order.MasterId.Value);

        ValidateRequirementsForCurrentStatus(order);

        if (order.OrderServices is null)
            throw new ArgumentException("Список услуг не может быть пустым.");

        var serviceIds = order.OrderServices
            .Select(x => x.ServiceId)
            .ToList();

        if (serviceIds.Any(id => id <= 0))
            throw new ArgumentException(
                "Обнаружен некорректный идентификатор услуги.");

        if (serviceIds.Distinct().Count() != serviceIds.Count)
            throw new ArgumentException(
                "Одна и та же услуга не может быть добавлена несколько раз.");

        foreach (var orderService in order.OrderServices)
        {
            if (orderService.Quantity <= 0)
                throw new ArgumentException(
                    "Количество каждой услуги должно быть больше нуля.");

            var service = await _serviceRepository.GetByIdAsync(
                orderService.ServiceId);

            if (service is null)
                throw new InvalidOperationException(
                    $"Услуга с ID {orderService.ServiceId} не найдена.");

            if (service.Price <= 0)
                throw new InvalidOperationException(
                    "Цена услуги должна быть больше нуля.");
        }
    }

    private async Task SetCurrentPricesAsync(RepairOrder order)
    {
        foreach (var orderService in order.OrderServices)
        {
            var service = await _serviceRepository.GetByIdAsync(
                orderService.ServiceId);

            if (service is null)
                throw new InvalidOperationException(
                    $"Услуга с ID {orderService.ServiceId} не найдена.");

            orderService.PriceAtCreation = service.Price;
        }
    }

    private async Task ValidateMasterAsync(int masterId)
    {
        if (masterId <= 0)
            throw new ArgumentException("Некорректный идентификатор мастера.");

        var master = await _masterRepository.GetByIdAsync(masterId);

        if (master is null)
            throw new InvalidOperationException("Выбранный мастер не найден.");
    }

    private static void ValidateRequirementsForCurrentStatus(
        RepairOrder order)
    {
        if (order.Status == OrderStatus.InProgress &&
            order.MasterId is null)
        {
            throw new InvalidOperationException(
                "Для заявки в работе необходимо назначить мастера.");
        }

        if ((order.Status == OrderStatus.Completed ||
             order.Status == OrderStatus.Issued) &&
            order.OrderServices.Count == 0)
        {
            throw new InvalidOperationException(
                "Для выполненной или выданной заявки необходима хотя бы одна услуга.");
        }
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("ID должен быть больше нуля.");
    }

    private static void ValidateStatus(OrderStatus status)
    {
        if (!Enum.IsDefined(typeof(OrderStatus), status))
            throw new ArgumentException("Указан неизвестный статус заявки.");
    }


    private async Task SetPricesForNewServicesAsync(
        RepairOrder order,
        RepairOrder existingOrder)
    {
        foreach (var orderService in order.OrderServices)
        {
            var existingService = existingOrder.OrderServices
                .FirstOrDefault(x => x.ServiceId == orderService.ServiceId);

            if (existingService is not null)
            {
                // Услуга уже была в заявке.
                // Сохраняем цену, которая действовала при её добавлении.
                orderService.PriceAtCreation = existingService.PriceAtCreation;
            }
            else
            {
                // Новая услуга — получаем актуальную цену из прайс-листа.
                var service = await _serviceRepository.GetByIdAsync(
                    orderService.ServiceId);

                if (service is null)
                    throw new InvalidOperationException(
                        $"Услуга с ID {orderService.ServiceId} не найдена.");

                orderService.PriceAtCreation = service.Price;
            }
        }
    }

}
