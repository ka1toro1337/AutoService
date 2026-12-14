
using AutoService.Core.Enums;
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Dialogs;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.ViewModels.Base;
using AutoService.WPF.Views.RepairOrders;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace AutoService.WPF.ViewModels.RepairOrders;

public partial class RepairOrdersViewModel : ViewModelBase
{
    private readonly IRepairOrderService _orderService;
    private readonly IClientService _clientService;
    private readonly ICarService _carService;
    private readonly IMasterService _masterService;
    private readonly IServiceService _serviceService;
    private readonly IDialogService _dialogService;
    private readonly INotificationService _notificationService;

    private bool _isOpeningWindow;

    [ObservableProperty]
    private ObservableCollection<RepairOrder> _orders = new();

    [ObservableProperty]
    private RepairOrder? _selectedOrder;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private DateTime? _startDate;

    [ObservableProperty]
    private DateTime? _endDate;

    [ObservableProperty]
    private StatusFilterOption? _selectedStatusFilter;

    public ObservableCollection<StatusFilterOption> StatusOptions { get; } =
        new()
        {
            new("Все статусы", null),
            new("Новая", OrderStatus.New),
            new("В работе", OrderStatus.InProgress),
            new("Выполнена", OrderStatus.Completed),
            new("Выдана", OrderStatus.Issued)
        };

    public RepairOrdersViewModel(
        IRepairOrderService orderService,
        IClientService clientService,
        ICarService carService,
        IMasterService masterService,
        IServiceService serviceService,
        IDialogService dialogService,
        INotificationService notificationService)
    {
        _orderService = orderService;
        _clientService = clientService;
        _carService = carService;
        _masterService = masterService;
        _serviceService = serviceService;
        _dialogService = dialogService;
        _notificationService = notificationService;

        SelectedStatusFilter = StatusOptions[0];
    }

    partial void OnSelectedOrderChanged(RepairOrder? value)
    {
        EditOrderCommand.NotifyCanExecuteChanged();
        DeleteOrderCommand.NotifyCanExecuteChanged();
        ChangeStatusCommand.NotifyCanExecuteChanged();
    }

    private bool CanEditOrder()
    {
        return SelectedOrder is not null && !IsLoading;
    }

    private bool CanDeleteOrder()
    {
        return SelectedOrder?.Status == OrderStatus.New && !IsLoading;
    }

    private bool CanChangeStatus()
    {
        return SelectedOrder is not null
               && SelectedOrder.Status != OrderStatus.Issued
               && !IsLoading;
    }

    partial void OnIsLoadingChanged(bool value)
    {
        EditOrderCommand.NotifyCanExecuteChanged();
        DeleteOrderCommand.NotifyCanExecuteChanged();
        ChangeStatusCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private async Task LoadOrdersAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            List<RepairOrder> orders;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                orders = await _orderService.SearchAsync(
                    SearchText.Trim());
            }
            else if (StartDate.HasValue && EndDate.HasValue)
            {
                orders = await _orderService.GetByPeriodAsync(
                    StartDate.Value.Date,
                    EndDate.Value.Date);
            }
            else
            {
                orders = await _orderService.GetAllAsync();
            }

            if (StartDate.HasValue && EndDate.HasValue)
            {
                var start = StartDate.Value.Date;
                var end = EndDate.Value.Date;

                orders = orders
                    .Where(x =>
                        x.DateReceived.Date >= start &&
                        x.DateReceived.Date <= end)
                    .ToList();
            }

            if (SelectedStatusFilter?.Status is OrderStatus status)
            {
                orders = orders
                    .Where(x => x.Status == status)
                    .ToList();
            }

            Orders = new ObservableCollection<RepairOrder>(orders);
            SelectedOrder = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            _notificationService.ShowError(
                $"Не удалось загрузить заявки: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        await LoadOrdersAsync();
    }

    [RelayCommand]
    private async Task ResetFiltersAsync()
    {
        SearchText = string.Empty;
        SelectedStatusFilter = StatusOptions[0];
        StartDate = null;
        EndDate = null;

        await LoadOrdersAsync();
    }

    [RelayCommand]
    private async Task AddOrderAsync()
    {
        await OpenEditWindowAsync();
    }

    [RelayCommand(CanExecute = nameof(CanEditOrder))]
    private async Task EditOrderAsync()
    {
        if (SelectedOrder is null)
            return;

        await OpenEditWindowAsync(SelectedOrder.Id);
    }

    private async Task OpenEditWindowAsync(int? orderId = null)
    {
        if (_isOpeningWindow)
            return;

        try
        {
            _isOpeningWindow = true;

            RepairOrder? order = null;

            if (orderId.HasValue)
            {
                order = await _orderService.GetByIdAsync(orderId.Value);

                if (order is null)
                {
                    _notificationService.ShowWarning(
                        "Заявка не найдена.");

                    return;
                }
            }

            var viewModel = new RepairOrderEditViewModel(
                _orderService,
                _clientService,
                _carService,
                _masterService,
                _serviceService,
                _notificationService,
                order);

            var window = new RepairOrderEditWindow
            {
                DataContext = viewModel,
                Owner = Application.Current.MainWindow
            };

            viewModel.CloseRequested += window.Close;

            await viewModel.InitializeAsync();

            if (!string.IsNullOrWhiteSpace(viewModel.ErrorMessage))
            {
                _notificationService.ShowError(
                    $"Не удалось загрузить данные заявки: " +
                    viewModel.ErrorMessage);

                return;
            }

            window.ShowDialog();

            await LoadOrdersAsync();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось открыть заявку: {ex.Message}");
        }
        finally
        {
            _isOpeningWindow = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanDeleteOrder))]
    private async Task DeleteOrderAsync()
    {
        if (SelectedOrder is null)
            return;

        var orderId = SelectedOrder.Id;

        bool confirmed = _dialogService.Confirm(
            $"Вы действительно хотите удалить заявку №{orderId}?",
            "Подтверждение удаления");

        if (!confirmed)
            return;

        try
        {
            IsLoading = true;

            await _orderService.DeleteAsync(orderId);

            SelectedOrder = null;

            _notificationService.ShowSuccess(
                $"Заявка №{orderId} успешно удалена.");

            await LoadOrdersWithoutLoadingAsync();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось удалить заявку: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanChangeStatus))]
    private async Task ChangeStatusAsync()
    {
        if (SelectedOrder is null)
            return;

        var orderId = SelectedOrder.Id;
        var currentStatus = SelectedOrder.Status;

        var nextStatus = currentStatus switch
        {
            OrderStatus.New => OrderStatus.InProgress,
            OrderStatus.InProgress => OrderStatus.Completed,
            OrderStatus.Completed => OrderStatus.Issued,
            _ => (OrderStatus?)null
        };

        if (nextStatus is null)
        {
            _notificationService.ShowWarning(
                "Для этой заявки больше нет доступных переходов статуса.");

            return;
        }

        var statusName = nextStatus.Value switch
        {
            OrderStatus.InProgress => "В работе",
            OrderStatus.Completed => "Выполнена",
            OrderStatus.Issued => "Выдана",
            _ => nextStatus.Value.ToString()
        };

        bool confirmed = _dialogService.Confirm(
            $"Перевести заявку №{orderId} в статус «{statusName}»?",
            "Изменение статуса");

        if (!confirmed)
            return;

        try
        {
            IsLoading = true;

            await _orderService.ChangeStatusAsync(
                orderId,
                nextStatus.Value);

            _notificationService.ShowSuccess(
                $"Заявка №{orderId} переведена в статус «{statusName}».");

            await LoadOrdersWithoutLoadingAsync();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось изменить статус заявки: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task FilterByPeriodAsync()
    {
        if (StartDate is null || EndDate is null)
        {
            _notificationService.ShowWarning(
                "Укажите начальную и конечную даты.");

            return;
        }

        if (StartDate.Value.Date > EndDate.Value.Date)
        {
            _notificationService.ShowWarning(
                "Начальная дата не может быть позже конечной.");

            return;
        }

        await LoadOrdersAsync();
    }

    private async Task LoadOrdersWithoutLoadingAsync()
    {
        try
        {
            ErrorMessage = string.Empty;

            List<RepairOrder> orders;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                orders = await _orderService.SearchAsync(
                    SearchText.Trim());
            }
            else if (StartDate.HasValue && EndDate.HasValue)
            {
                orders = await _orderService.GetByPeriodAsync(
                    StartDate.Value.Date,
                    EndDate.Value.Date);
            }
            else
            {
                orders = await _orderService.GetAllAsync();
            }

            if (StartDate.HasValue && EndDate.HasValue)
            {
                var start = StartDate.Value.Date;
                var end = EndDate.Value.Date;

                orders = orders
                    .Where(x =>
                        x.DateReceived.Date >= start &&
                        x.DateReceived.Date <= end)
                    .ToList();
            }

            if (SelectedStatusFilter?.Status is OrderStatus status)
            {
                orders = orders
                    .Where(x => x.Status == status)
                    .ToList();
            }

            Orders = new ObservableCollection<RepairOrder>(orders);
            SelectedOrder = null;
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось обновить заявки: {ex.Message}");
        }
    }
}

public record StatusFilterOption(
    string Name,
    OrderStatus? Status);
