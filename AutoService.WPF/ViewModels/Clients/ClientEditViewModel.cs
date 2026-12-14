
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AutoService.WPF.ViewModels.Clients;

public partial class ClientEditViewModel : ViewModelBase
{
    private readonly IClientService _clientService;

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

    public ClientEditViewModel(IClientService clientService)
    {
        _clientService = clientService;
    }

    public ClientEditViewModel(
        IClientService clientService,
        Client client) : this(clientService)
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
