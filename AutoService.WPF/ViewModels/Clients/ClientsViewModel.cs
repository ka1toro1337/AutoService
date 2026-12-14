
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Dialogs;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.ViewModels.Base;
using AutoService.WPF.Views.Clients;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;

namespace AutoService.WPF.ViewModels.Clients;

public partial class ClientsViewModel : ViewModelBase
{
    private readonly IClientService _clientService;
    private readonly IDialogService _dialogService;
    private readonly INotificationService _notificationService;

    private bool _hasLoaded;

    public ObservableCollection<Client> Clients { get; } = new();

    [ObservableProperty]
    private Client? _selectedClient;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public ClientsViewModel(
        IClientService clientService,
        IDialogService dialogService,
        INotificationService notificationService)
    {
        _clientService = clientService;
        _dialogService = dialogService;
        _notificationService = notificationService;
    }

    partial void OnSelectedClientChanged(Client? value)
    {
        EditClientCommand.NotifyCanExecuteChanged();
        DeleteClientCommand.NotifyCanExecuteChanged();
    }

    private bool CanEditClient()
    {
        return SelectedClient is not null;
    }

    private bool CanDeleteClient()
    {
        return SelectedClient is not null;
    }

    [RelayCommand]
    private async Task LoadClientsAsync()
    {
        if (IsLoading || _hasLoaded)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var clients = await _clientService.GetAllAsync();

            UpdateClients(clients);
            _hasLoaded = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Не удалось загрузить клиентов: {ex.Message}";
            _notificationService.ShowError(ErrorMessage);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SearchClientsAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var clients = string.IsNullOrWhiteSpace(SearchText)
                ? await _clientService.GetAllAsync()
                : await _clientService.SearchAsync(SearchText.Trim());

            UpdateClients(clients);
            _hasLoaded = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка поиска: {ex.Message}";
            _notificationService.ShowError(ErrorMessage);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddClientAsync()
    {
        var viewModel = new ClientEditViewModel(
            _clientService,
            _notificationService);

        var window = new ClientEditWindow(viewModel)
        {
            Owner = Application.Current.MainWindow
        };

        if (window.ShowDialog() == true)
            await SearchClientsAsync();
    }

    [RelayCommand(CanExecute = nameof(CanEditClient))]
    private async Task EditClientAsync()
    {
        if (SelectedClient is null)
            return;

        try
        {
            var client = await _clientService.GetByIdAsync(SelectedClient.Id);

            if (client is null)
            {
                ErrorMessage = "Клиент не найден.";
                _notificationService.ShowWarning(ErrorMessage);
                return;
            }

            var viewModel = new ClientEditViewModel(
                _clientService,
                _notificationService,
                client);

            var window = new ClientEditWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
                await SearchClientsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Не удалось открыть клиента: {ex.Message}";
            _notificationService.ShowError(ErrorMessage);
        }
    }

    [RelayCommand(CanExecute = nameof(CanDeleteClient))]
    private async Task DeleteClientAsync()
    {
        if (SelectedClient is null)
            return;

        var confirmed = _dialogService.Confirm(
            $"Удалить клиента {SelectedClient.LastName} {SelectedClient.FirstName}?",
            "Подтверждение удаления");

        if (!confirmed)
            return;

        try
        {
            await _clientService.DeleteAsync(SelectedClient.Id);

            _notificationService.ShowSuccess(
                "Клиент успешно удалён.");

            SelectedClient = null;

            await SearchClientsAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError(
                ex.Message,
                "Ошибка удаления клиента");

            _notificationService.ShowError(
                $"Не удалось удалить клиента: {ex.Message}");
        }
    }

    private void UpdateClients(List<Client> clients)
    {
        Clients.Clear();

        foreach (var client in clients)
            Clients.Add(client);

        SelectedClient = null;
    }
}
