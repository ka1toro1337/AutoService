
using System.Collections.ObjectModel;
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Dialogs;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.Views.Services;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AutoService.WPF.ViewModels.Services;

public partial class ServicesViewModel : ViewModelBase
{
    private readonly IServiceService _serviceService;
    private readonly IDialogService _dialogService;
    private readonly INotificationService _notificationService;

    [ObservableProperty]
    private ObservableCollection<Service> _services = new();

    [ObservableProperty]
    private Service? _selectedService;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public ServicesViewModel(
        IServiceService serviceService,
        IDialogService dialogService,
        INotificationService notificationService)
    {
        _serviceService = serviceService;
        _dialogService = dialogService;
        _notificationService = notificationService;
    }

    partial void OnSelectedServiceChanged(Service? value)
    {
        EditServiceCommand.NotifyCanExecuteChanged();
        DeleteServiceCommand.NotifyCanExecuteChanged();
    }

    private bool CanEditService()
    {
        return SelectedService is not null;
    }

    private bool CanDeleteService()
    {
        return SelectedService is not null;
    }

    [RelayCommand]
    private async Task LoadServicesAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var services = await _serviceService.GetAllAsync();

            Services = new ObservableCollection<Service>(services);
            SelectedService = null;
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось загрузить услуги: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddServiceAsync()
    {
        var viewModel = new ServiceEditViewModel(
            _serviceService,
            _notificationService);

        var window = new ServiceEditWindow(viewModel)
        {
            Owner = System.Windows.Application.Current.MainWindow
        };

        if (window.ShowDialog() == true)
            await LoadServicesAsync();
    }

    [RelayCommand(CanExecute = nameof(CanEditService))]
    private async Task EditServiceAsync()
    {
        if (SelectedService is null)
            return;

        try
        {
            var service = await _serviceService.GetByIdAsync(
                SelectedService.Id);

            if (service is null)
            {
                _notificationService.ShowWarning(
                    "Услуга не найдена.");

                return;
            }

            var viewModel = new ServiceEditViewModel(
                _serviceService,
                _notificationService,
                service);

            var window = new ServiceEditWindow(viewModel)
            {
                Owner = System.Windows.Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
                await LoadServicesAsync();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось открыть услугу: {ex.Message}");
        }
    }

    [RelayCommand(CanExecute = nameof(CanDeleteService))]
    private async Task DeleteServiceAsync()
    {
        if (SelectedService is null)
            return;

        bool confirmed = _dialogService.Confirm(
            $"Вы действительно хотите удалить услугу \"{SelectedService.Name}\"?",
            "Подтверждение удаления");

        if (!confirmed)
            return;

        try
        {
            await _serviceService.DeleteAsync(SelectedService.Id);

            SelectedService = null;

            _notificationService.ShowSuccess(
                "Услуга успешно удалена.");

            await LoadServicesAsync();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось удалить услугу: {ex.Message}");
        }
    }
}
