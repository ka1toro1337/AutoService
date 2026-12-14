
using System.Collections.ObjectModel;
using System.Windows;
using AutoService.Core.Enums;
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Dialogs;
using AutoService.WPF.ViewModels.Base;
using AutoService.WPF.Views.RepairOrders;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AutoService.WPF.ViewModels.RepairOrders;

public partial class RepairOrdersViewModel : ViewModelBase
{
    private readonly IRepairOrderService _orderService;
    private readonly IClientService _clientService;
    private readonly ICarService _carService;
    private readonly IMasterService _masterService;
    private readonly IServiceService _serviceService;
    private readonly IDialogService _dialogService;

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

    public ObservableCollection<StatusFilterOption> StatusOptions { get; } =
        new()
        {
            new("Все статусы", null),
            new("Новая", OrderStatus.New),
            new("В работе", OrderStatus.InProgress),
            new("Выполнена", OrderStatus.Completed),
            new("Выдана", OrderStatus.Issued)
        };

    [ObservableProperty]
    private StatusFilterOption? _selectedStatusFilter;

    public RepairOrdersViewModel(
        IRepairOrderService orderService,
        IClientService clientService,
        ICarService carService,
        IMasterService masterService,
        IServiceService serviceService,
        IDialogService dialogService)
    {
        _orderService = orderService;
        _clientService = clientService;
        _carService = carService;
        _masterService = masterService;
        _serviceService = serviceService;
        _dialogService = dialogService;

        SelectedStatusFilter = StatusOptions[0];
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
                orders = await _orderService.SearchAsync(SearchText);
            }
            else if (SelectedStatusFilter?.Status is OrderStatus status)
            {
                orders = await _orderService.GetByStatusAsync(status);
            }
            else
            {
                orders = await _orderService.GetAllAsync();
            }

            if (SelectedStatusFilter?.Status is OrderStatus selectedStatus)
            {
                orders = orders
                    .Where(x => x.Status == selectedStatus)
                    .ToList();
            }

            Orders = new ObservableCollection<RepairOrder>(orders);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            _dialogService.ShowError(
                ex.Message,
                "Ошибка загрузки заявок");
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

    [RelayCommand]
    private async Task EditOrderAsync()
    {
        if (SelectedOrder is null)
        {
            _dialogService.ShowError(
                "Выберите заявку для редактирования.",
                "Редактирование заявки");

            return;
        }

        await OpenEditWindowAsync(SelectedOrder.Id);
    }

    private async Task OpenEditWindowAsync(int? orderId = null)
    {
        try
        {
            RepairOrder? order = null;

            if (orderId.HasValue)
            {
                order = await _orderService.GetByIdAsync(orderId.Value);

                if (order is null)
                    throw new InvalidOperationException("Заявка не найдена.");
            }

            var viewModel = new RepairOrderEditViewModel(
                _orderService,
                _clientService,
                _carService,
                _masterService,
                _serviceService,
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
                _dialogService.ShowError(
                    viewModel.ErrorMessage,
                    "Ошибка загрузки данных");

                return;
            }

            window.ShowDialog();

            await LoadOrdersAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(
                ex.Message,
                "Ошибка открытия заявки");
        }
    }

    [RelayCommand]
    private async Task DeleteOrderAsync()
    {
        if (SelectedOrder is null)
        {
            _dialogService.ShowError(
                "Выберите заявку для удаления.",
                "Удаление заявки");

            return;
        }

        if (SelectedOrder.Status != OrderStatus.New)
        {
            _dialogService.ShowError(
                "Удалять можно только новые заявки.",
                "Удаление заявки");

            return;
        }

        bool confirmed = _dialogService.Confirm(
            $"Вы действительно хотите удалить заявку №{SelectedOrder.Id}?",
            "Подтверждение удаления");

        if (!confirmed)
            return;

        try
        {
            await _orderService.DeleteAsync(SelectedOrder.Id);
            await LoadOrdersAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(
                ex.Message,
                "Ошибка удаления заявки");
        }
    }


    [RelayCommand]
    private async Task ChangeStatusAsync()
    {
        if (SelectedOrder is null)
        {
            _dialogService.ShowError(
                "Выберите заявку.",
                "Изменение статуса");

            return;
        }

        if (SelectedOrder.Status == OrderStatus.Issued)
        {
            _dialogService.ShowError(
                "Заявка уже выдана клиенту.",
                "Изменение статуса");

            return;
        }

        var nextStatus = SelectedOrder.Status switch
        {
            OrderStatus.New => OrderStatus.InProgress,
            OrderStatus.InProgress => OrderStatus.Completed,
            OrderStatus.Completed => OrderStatus.Issued,
            _ => throw new InvalidOperationException(
                "Неизвестный статус заявки.")
        };

        var statusName = nextStatus switch
        {
            OrderStatus.InProgress => "В работе",
            OrderStatus.Completed => "Выполнена",
            OrderStatus.Issued => "Выдана",
            _ => nextStatus.ToString()
        };

        bool confirmed = _dialogService.Confirm(
            $"Перевести заявку №{SelectedOrder.Id} в статус «{statusName}»?",
            "Изменение статуса");

        if (!confirmed)
            return;

        try
        {
            await _orderService.ChangeStatusAsync(
                SelectedOrder.Id,
                nextStatus);

            await LoadOrdersAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(
                ex.Message,
                "Не удалось изменить статус");
        }
    }

    [RelayCommand]
    private async Task FilterByPeriodAsync()
    {
        if (StartDate is null || EndDate is null)
        {
            _dialogService.ShowError(
                "Укажите начальную и конечную даты.",
                "Фильтр по периоду");

            return;
        }

        if (StartDate.Value.Date > EndDate.Value.Date)
        {
            _dialogService.ShowError(
                "Начальная дата не может быть позже конечной.",
                "Фильтр по периоду");

            return;
        }

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var orders = await _orderService.GetByPeriodAsync(
                StartDate.Value,
                EndDate.Value);

            if (SelectedStatusFilter?.Status is OrderStatus status)
            {
                orders = orders
                    .Where(x => x.Status == status)
                    .ToList();
            }

            Orders = new ObservableCollection<RepairOrder>(orders);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(
                ex.Message,
                "Ошибка фильтрации");
        }
        finally
        {
            IsLoading = false;
        }
    }

}

public record StatusFilterOption(
    string Name,
    OrderStatus? Status);
