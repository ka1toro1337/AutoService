
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AutoService.WPF.ViewModels.Clients;

public partial class ClientEditViewModel : ViewModelBase
{
    private readonly IClientService _clientService;
    private readonly INotificationService _notificationService;

    private readonly Client? _originalClient;

    [ObservableProperty]
    private string _lastName = string.Empty;

    [ObservableProperty]
    private string _firstName = string.Empty;

    [ObservableProperty]
    private string _patronymic = string.Empty;

    [ObservableProperty]
    private string _phone = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public bool IsEditMode => _originalClient is not null;

    public event Action<bool>? CloseRequested;

    public ClientEditViewModel(
        IClientService clientService,
        INotificationService notificationService)
    {
        _clientService = clientService;
        _notificationService = notificationService;
    }

    public ClientEditViewModel(
        IClientService clientService,
        INotificationService notificationService,
        Client client)
        : this(clientService, notificationService)
    {
        _originalClient = client;

        LastName = client.LastName;
        FirstName = client.FirstName;
        Patronymic = client.Patronymic ?? string.Empty;
        Phone = client.Phone;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(LastName) ||
                string.IsNullOrWhiteSpace(FirstName) ||
                string.IsNullOrWhiteSpace(Phone))
            {
                ErrorMessage = "Заполните фамилию, имя и телефон.";
                return;
            }

            if (_originalClient is null)
            {
                var client = new Client
                {
                    LastName = LastName.Trim(),
                    FirstName = FirstName.Trim(),
                    Patronymic = string.IsNullOrWhiteSpace(Patronymic)
                        ? null
                        : Patronymic.Trim(),
                    Phone = Phone.Trim()
                };

                await _clientService.AddAsync(client);

                _notificationService.ShowSuccess(
                    "Клиент успешно добавлен.");
            }
            else
            {
                _originalClient.LastName = LastName.Trim();
                _originalClient.FirstName = FirstName.Trim();
                _originalClient.Patronymic =
                    string.IsNullOrWhiteSpace(Patronymic)
                        ? null
                        : Patronymic.Trim();
                _originalClient.Phone = Phone.Trim();

                await _clientService.UpdateAsync(_originalClient);

                _notificationService.ShowSuccess(
                    "Данные клиента успешно обновлены.");
            }

            CloseRequested?.Invoke(true);
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось сохранить клиента: {ex.Message}");
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseRequested?.Invoke(false);
    }
}
