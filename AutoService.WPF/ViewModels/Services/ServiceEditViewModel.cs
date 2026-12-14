
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using System.Xml.Linq;

namespace AutoService.WPF.ViewModels.Services;

public partial class ServiceEditViewModel : ViewModelBase
{
    private readonly IServiceService _serviceService;
    private readonly Service? _originalService;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _priceText = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public bool IsEditMode => _originalService is not null;

    public string WindowTitle => IsEditMode
        ? "Редактирование услуги"
        : "Добавление услуги";

    public event Action<bool>? CloseRequested;

    public ServiceEditViewModel(IServiceService serviceService)
    {
        _serviceService = serviceService;
    }

    public ServiceEditViewModel(
        IServiceService serviceService,
        Service service) : this(serviceService)
    {
        _originalService = service;

        Name = service.Name;
        PriceText = service.Price.ToString(
            "0.00",
            CultureInfo.CurrentCulture);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Введите название услуги.";
            return;
        }

        if (!decimal.TryParse(
                PriceText,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal price))
        {
            ErrorMessage = "Введите корректную цену.";
            return;
        }

        var service = new Service
        {
            Id = _originalService?.Id ?? 0,
            Name = Name.Trim(),
            Price = price
        };

        try
        {
            if (_originalService is null)
            {
                await _serviceService.AddAsync(service);
            }
            else
            {
                await _serviceService.UpdateAsync(service);
            }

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
