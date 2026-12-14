
using System.Collections.ObjectModel;
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Dialogs;
using AutoService.WPF.Views.Services;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AutoService.WPF.ViewModels.Services;

public partial class ServicesViewModel : ViewModelBase
{
    private readonly IServiceService _serviceService;
    private readonly IDialogService _dialogService;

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
        IDialogService dialogService)
    {
        _serviceService = serviceService;
        _dialogService = dialogService;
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
            ErrorMessage = $"Не удалось загрузить услуги: {ex.Message}";

            _dialogService.ShowError(
                ex.Message,
                "Ошибка загрузки услуг");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddServiceAsync()
    {
        var viewModel = new ServiceEditViewModel(_serviceService);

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
                ErrorMessage = "Услуга не найдена.";

                _dialogService.ShowError(
                    ErrorMessage,
                    "Редактирование услуги");

                return;
            }

            var viewModel = new ServiceEditViewModel(
                _serviceService,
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
            _dialogService.ShowError(
                ex.Message,
                "Ошибка открытия услуги");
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

            await LoadServicesAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(
                ex.Message,
                "Ошибка удаления услуги");
        }
    }
}
