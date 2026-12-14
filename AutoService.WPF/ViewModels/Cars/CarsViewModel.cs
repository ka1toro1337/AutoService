
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Dialogs;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.ViewModels.Base;
using AutoService.WPF.Views.Cars;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;

namespace AutoService.WPF.ViewModels.Cars;

public partial class CarsViewModel : ViewModelBase
{
    private readonly ICarService _carService;
    private readonly IClientService _clientService;
    private readonly IDialogService _dialogService;
    private readonly INotificationService _notificationService;

    private bool _hasLoaded;

    public ObservableCollection<Car> Cars { get; } = new();

    [ObservableProperty]
    private Car? _selectedCar;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public CarsViewModel(
        ICarService carService,
        IClientService clientService,
        IDialogService dialogService,
        INotificationService notificationService)
    {
        _carService = carService;
        _clientService = clientService;
        _dialogService = dialogService;
        _notificationService = notificationService;
    }

    partial void OnSelectedCarChanged(Car? value)
    {
        EditCarCommand.NotifyCanExecuteChanged();
        DeleteCarCommand.NotifyCanExecuteChanged();
    }

    private bool CanEditCar()
    {
        return SelectedCar is not null;
    }

    private bool CanDeleteCar()
    {
        return SelectedCar is not null;
    }

    [RelayCommand]
    private async Task LoadCarsAsync()
    {
        if (IsLoading || _hasLoaded)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var cars = await _carService.GetAllAsync();

            UpdateCars(cars);
            _hasLoaded = true;
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось загрузить автомобили: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SearchCarsAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var cars = string.IsNullOrWhiteSpace(SearchText)
                ? await _carService.GetAllAsync()
                : await _carService.SearchByLicensePlateAsync(
                    SearchText.Trim());

            UpdateCars(cars);
            _hasLoaded = true;
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Ошибка поиска автомобилей: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddCarAsync()
    {
        var viewModel = new CarEditViewModel(
            _carService,
            _clientService,
            _notificationService);

        var window = new CarEditWindow(viewModel)
        {
            Owner = Application.Current.MainWindow
        };

        if (window.ShowDialog() == true)
            await SearchCarsAsync();
    }

    [RelayCommand(CanExecute = nameof(CanEditCar))]
    private async Task EditCarAsync()
    {
        if (SelectedCar is null)
            return;

        try
        {
            var car = await _carService.GetByIdAsync(SelectedCar.Id);

            if (car is null)
            {
                _notificationService.ShowWarning(
                    "Автомобиль не найден.");

                return;
            }

            var viewModel = new CarEditViewModel(
                _carService,
                _clientService,
                _notificationService,
                car);

            var window = new CarEditWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
                await SearchCarsAsync();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось открыть автомобиль: {ex.Message}");
        }
    }

    [RelayCommand(CanExecute = nameof(CanDeleteCar))]
    private async Task DeleteCarAsync()
    {
        if (SelectedCar is null)
            return;

        bool confirmed = _dialogService.Confirm(
            $"Удалить автомобиль {SelectedCar.Brand} " +
            $"{SelectedCar.Model} ({SelectedCar.LicensePlate})?",
            "Подтверждение удаления");

        if (!confirmed)
            return;

        try
        {
            await _carService.DeleteAsync(SelectedCar.Id);

            SelectedCar = null;

            _notificationService.ShowSuccess(
                "Автомобиль успешно удалён.");

            await SearchCarsAsync();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось удалить автомобиль: {ex.Message}");
        }
    }

    private void UpdateCars(List<Car> cars)
    {
        Cars.Clear();

        foreach (var car in cars)
            Cars.Add(car);

        SelectedCar = null;
    }
}
