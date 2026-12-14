
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AutoService.WPF.ViewModels.Cars;

public partial class CarEditViewModel : ViewModelBase
{
    private readonly ICarService _carService;
    private readonly IClientService _clientService;
    private readonly Car? _originalCar;

    public string WindowTitle => IsEditMode
    ? "Редактирование автомобиля"
    : "Добавление автомобиля";

    public ObservableCollection<Client> Clients { get; } = new();

    [ObservableProperty]
    private string _brand = string.Empty;

    [ObservableProperty]
    private string _model = string.Empty;

    [ObservableProperty]
    private string _yearText = string.Empty;

    [ObservableProperty]
    private string _licensePlate = string.Empty;

    [ObservableProperty]
    private Client? _selectedClient;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    public bool IsEditMode => _originalCar is not null;

    public event Action<bool>? CloseRequested;

    // Добавление
    public CarEditViewModel(
        ICarService carService,
        IClientService clientService)
    {
        _carService = carService;
        _clientService = clientService;
    }

    // Редактирование
    public CarEditViewModel(
        ICarService carService,
        IClientService clientService,
        Car car)
        : this(carService, clientService)
    {
        _originalCar = car;

        Brand = car.Brand;
        Model = car.Model;
        YearText = car.Year.ToString();
        LicensePlate = car.LicensePlate;
    }

    public async Task InitializeAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var clients = await _clientService.GetAllAsync();

            Clients.Clear();

            foreach (var client in clients)
                Clients.Add(client);

            if (_originalCar is not null)
            {
                SelectedClient = Clients.FirstOrDefault(
                    x => x.Id == _originalCar.ClientId);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Не удалось загрузить список клиентов: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ErrorMessage = string.Empty;

        if (!int.TryParse(YearText, out int year))
        {
            ErrorMessage = "Введите корректный год выпуска.";
            return;
        }

        if (SelectedClient is null)
        {
            ErrorMessage = "Выберите владельца автомобиля.";
            return;
        }

        var car = new Car
        {
            Id = _originalCar?.Id ?? 0,
            Brand = Brand.Trim(),
            Model = Model.Trim(),
            Year = year,
            LicensePlate = LicensePlate.Trim(),
            ClientId = SelectedClient.Id
        };

        try
        {
            if (_originalCar is null)
                await _carService.AddAsync(car);
            else
                await _carService.UpdateAsync(car);

            CloseRequested?.Invoke(true);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseRequested?.Invoke(false);
    }
}
