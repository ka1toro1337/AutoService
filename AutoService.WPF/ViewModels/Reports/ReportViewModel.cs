
using System.Collections.ObjectModel;
using AutoService.Core.Enums;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Dialogs;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AutoService.WPF.ViewModels.Reports;

public partial class ReportViewModel : ViewModelBase
{
    private readonly IRepairOrderService _orderService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private DateTime? _startDate = DateTime.Today.AddMonths(-1);

    [ObservableProperty]
    private DateTime? _endDate = DateTime.Today;

    [ObservableProperty]
    private int _newOrdersCount;

    [ObservableProperty]
    private int _inProgressOrdersCount;

    [ObservableProperty]
    private int _completedOrdersCount;

    [ObservableProperty]
    private int _issuedOrdersCount;

    [ObservableProperty]
    private decimal _issuedOrdersTotal;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasReport;

    public ObservableCollection<StatusReportItem> StatusItems { get; } = new();

    public ReportViewModel(
        IRepairOrderService orderService,
        IDialogService dialogService)
    {
        _orderService = orderService;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task GenerateReportAsync()
    {
        if (StartDate is null || EndDate is null)
        {
            _dialogService.ShowError(
                "Укажите начальную и конечную даты.",
                "Формирование отчёта");

            return;
        }

        if (StartDate.Value.Date > EndDate.Value.Date)
        {
            _dialogService.ShowError(
                "Начальная дата не может быть позже конечной.",
                "Формирование отчёта");

            return;
        }

        try
        {
            IsLoading = true;
            HasReport = false;

            var orders = await _orderService.GetByPeriodAsync(
                StartDate.Value,
                EndDate.Value);

            NewOrdersCount = orders.Count(
                x => x.Status == OrderStatus.New);

            InProgressOrdersCount = orders.Count(
                x => x.Status == OrderStatus.InProgress);

            CompletedOrdersCount = orders.Count(
                x => x.Status == OrderStatus.Completed);

            IssuedOrdersCount = orders.Count(
                x => x.Status == OrderStatus.Issued);

            IssuedOrdersTotal = orders
                .Where(x => x.Status == OrderStatus.Issued)
                .Sum(x => x.TotalAmount);

            StatusItems.Clear();

            StatusItems.Add(new StatusReportItem(
                "Новая", NewOrdersCount));

            StatusItems.Add(new StatusReportItem(
                "В работе", InProgressOrdersCount));

            StatusItems.Add(new StatusReportItem(
                "Выполнена", CompletedOrdersCount));

            StatusItems.Add(new StatusReportItem(
                "Выдана", IssuedOrdersCount));

            HasReport = true;
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(
                ex.Message,
                "Ошибка формирования отчёта");
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public record StatusReportItem(string StatusName, int Count);
