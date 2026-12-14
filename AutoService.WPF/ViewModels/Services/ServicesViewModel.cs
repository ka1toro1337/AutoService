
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
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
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
        var window = new ServiceEditWindow(viewModel);

        window.Owner = System.Windows.Application.Current.MainWindow;

        bool? result = window.ShowDialog();

        if (result == true)
            await LoadServicesAsync();
    }

    [RelayCommand]
    private async Task EditServiceAsync()
    {
        if (SelectedService is null)
        {
            _dialogService.ShowError(
                "Выберите услугу для редактирования.",
                "Редактирование услуги");

            return;
        }

        var viewModel = new ServiceEditViewModel(
            _serviceService,
            SelectedService);

        var window = new ServiceEditWindow(viewModel);

        window.Owner = System.Windows.Application.Current.MainWindow;

        bool? result = window.ShowDialog();

        if (result == true)
            await LoadServicesAsync();
    }

    [RelayCommand]
    private async Task DeleteServiceAsync()
    {
        if (SelectedService is null)
        {
            _dialogService.ShowError(
                "Выберите услугу для удаления.",
                "Удаление услуги");

            return;
        }

        bool confirmed = _dialogService.Confirm(
            $"Вы действительно хотите удалить услугу \"{SelectedService.Name}\"?",
            "Подтверждение удаления");

        if (!confirmed)
            return;

        try
        {
            await _serviceService.DeleteAsync(SelectedService.Id);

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
