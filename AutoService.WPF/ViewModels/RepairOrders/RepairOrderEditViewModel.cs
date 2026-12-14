
using AutoService.Core.Enums;
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AutoService.WPF.ViewModels.RepairOrders;

public partial class RepairOrderEditViewModel : ViewModelBase
{
    private readonly IRepairOrderService _orderService;
    private readonly IClientService _clientService;
    private readonly ICarService _carService;
    private readonly IMasterService _masterService;
    private readonly IServiceService _serviceService;
    private readonly INotificationService _notificationService;

    private readonly int? _orderId;
    private bool _isInitializing;
    private int _carLoadingVersion;

    public bool IsEditMode => _orderId.HasValue;

    public string WindowTitle =>
        IsEditMode ? "Редактирование заявки" : "Новая заявка";

    public ObservableCollection<Client> Clients { get; } = new();
    public ObservableCollection<Car> Cars { get; } = new();
    public ObservableCollection<Master> Masters { get; } = new();
    public ObservableCollection<Service> Services { get; } = new();
    public ObservableCollection<OrderService> OrderServices { get; } = new();

    [ObservableProperty]
    private Client? _selectedClient;

    [ObservableProperty]
    private Car? _selectedCar;

    [ObservableProperty]
    private Master? _selectedMaster;

    [ObservableProperty]
    private Service? _selectedService;

    [ObservableProperty]
    private OrderService? _selectedOrderService;

    [ObservableProperty]
    private string _faultDescription = string.Empty;

    [ObservableProperty]
    private DateTime _dateReceived = DateTime.Now;

    [ObservableProperty]
    private int _quantity = 1;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isLoadingCars;

    public event Action? CloseRequested;

    public RepairOrderEditViewModel(
        IRepairOrderService orderService,
        IClientService clientService,
        ICarService carService,
        IMasterService masterService,
        IServiceService serviceService,
        INotificationService notificationService,
        RepairOrder? order = null)
    {
        _orderService = orderService;
        _clientService = clientService;
        _carService = carService;
        _masterService = masterService;
        _serviceService = serviceService;
        _notificationService = notificationService;

        _orderId = order?.Id;
    }

    public async Task InitializeAsync()
    {
        try
        {
            _isInitializing = true;
            ErrorMessage = string.Empty;

            var clientsTask = _clientService.GetAllAsync();
            var mastersTask = _masterService.GetAllAsync();
            var servicesTask = _serviceService.GetAllAsync();

            await Task.WhenAll(clientsTask, mastersTask, servicesTask);

            foreach (var client in clientsTask.Result)
                Clients.Add(client);

            foreach (var master in mastersTask.Result)
                Masters.Add(master);

            foreach (var service in servicesTask.Result)
                Services.Add(service);

            if (_orderId.HasValue)
            {
                var order = await _orderService.GetByIdAsync(_orderId.Value);

                if (order is null)
                    throw new InvalidOperationException("Заявка не найдена.");

                DateReceived = order.DateReceived;
                FaultDescription = order.FaultDescription;

                SelectedClient = Clients.FirstOrDefault(
                    x => x.Id == order.ClientId);

                if (SelectedClient is null)
                    throw new InvalidOperationException("Клиент заявки не найден.");

                var cars = await _carService.GetByClientIdAsync(SelectedClient.Id);

                foreach (var car in cars)
                    Cars.Add(car);

                SelectedCar = Cars.FirstOrDefault(
                    x => x.Id == order.CarId);

                SelectedMaster = Masters.FirstOrDefault(
                    x => x.Id == order.MasterId);

                foreach (var item in order.OrderServices)
                {
                    OrderServices.Add(new OrderService
                    {
                        ServiceId = item.ServiceId,
                        Quantity = item.Quantity,
                        PriceAtCreation = item.PriceAtCreation,
                        Service = item.Service
                    });
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            _isInitializing = false;
        }
    }

    partial void OnSelectedClientChanged(Client? value)
    {
        if (_isInitializing)
            return;

        _ = LoadCarsAsync(value);
    }

    private async Task LoadCarsAsync(Client? client)
    {
        int loadingVersion = ++_carLoadingVersion;

        Cars.Clear();
        SelectedCar = null;

        if (client is null)
            return;

        try
        {
            IsLoadingCars = true;

            var cars = await _carService.GetByClientIdAsync(client.Id);

            if (loadingVersion != _carLoadingVersion)
                return;

            foreach (var car in cars)
                Cars.Add(car);

            if (Cars.Count == 0)
            {
                _notificationService.ShowInfo(
                    "У выбранного клиента пока нет автомобилей.");
            }
        }
        catch (Exception ex)
        {
            if (loadingVersion == _carLoadingVersion)
            {
                _notificationService.ShowError(
                    $"Не удалось загрузить автомобили: {ex.Message}");
            }
        }
        finally
        {
            if (loadingVersion == _carLoadingVersion)
                IsLoadingCars = false;
        }
    }

    [RelayCommand]
    private void AddService()
    {
        ErrorMessage = string.Empty;

        if (SelectedService is null)
        {
            ErrorMessage = "Выберите услугу.";
            return;
        }

        if (Quantity <= 0)
        {
            ErrorMessage = "Количество должно быть больше нуля.";
            return;
        }

        if (OrderServices.Any(x => x.ServiceId == SelectedService.Id))
        {
            ErrorMessage = "Эта услуга уже добавлена в заявку.";
            return;
        }

        OrderServices.Add(new OrderService
        {
            ServiceId = SelectedService.Id,
            Quantity = Quantity,
            PriceAtCreation = SelectedService.Price,
            Service = SelectedService
        });

        SelectedService = null;
        Quantity = 1;
    }

    [RelayCommand]
    private void RemoveService()
    {
        ErrorMessage = string.Empty;

        if (SelectedOrderService is null)
        {
            ErrorMessage = "Выберите услугу для удаления.";
            return;
        }

        OrderServices.Remove(SelectedOrderService);
        SelectedOrderService = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ErrorMessage = string.Empty;

        if (SelectedClient is null)
        {
            ErrorMessage = "Выберите клиента.";
            return;
        }

        if (SelectedCar is null)
        {
            ErrorMessage = "Выберите автомобиль.";
            return;
        }

        if (SelectedCar.ClientId != SelectedClient.Id)
        {
            ErrorMessage = "Выбранный автомобиль не принадлежит этому клиенту.";
            return;
        }

        if (string.IsNullOrWhiteSpace(FaultDescription))
        {
            ErrorMessage = "Укажите описание неисправности.";
            return;
        }

        try
        {
            OrderStatus status = OrderStatus.New;

            if (_orderId.HasValue)
            {
                var existingOrder = await _orderService.GetByIdAsync(_orderId.Value);

                if (existingOrder is null)
                    throw new InvalidOperationException("Заявка не найдена.");

                status = existingOrder.Status;
            }

            var order = new RepairOrder
            {
                Id = _orderId ?? 0,
                DateReceived = DateReceived,
                FaultDescription = FaultDescription.Trim(),
                ClientId = SelectedClient.Id,
                CarId = SelectedCar.Id,
                MasterId = SelectedMaster?.Id,
                Status = status,

                OrderServices = OrderServices.Select(x => new OrderService
                {
                    ServiceId = x.ServiceId,
                    Quantity = x.Quantity,
                    PriceAtCreation = x.PriceAtCreation,
                    Service = x.Service
                }).ToList()
            };

            if (IsEditMode)
            {
                await _orderService.UpdateAsync(order);
                _notificationService.ShowSuccess("Заявка успешно обновлена.");
            }
            else
            {
                await _orderService.AddAsync(order);
                _notificationService.ShowSuccess("Заявка успешно создана.");
            }

            CloseRequested?.Invoke();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось сохранить заявку: {ex.Message}");
        }
    }
}
