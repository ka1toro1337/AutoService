
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AutoService.WPF.ViewModels.Clients;

public partial class ClientsViewModel : ViewModelBase
{
    private readonly IClientService _clientService;

    public ObservableCollection<Client> Clients { get; } = new();

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public ClientsViewModel(IClientService clientService)
    {
        _clientService = clientService;
    }

    [RelayCommand]
    private async Task LoadClientsAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var clients = await _clientService.GetAllAsync();

            UpdateClients(clients);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Не удалось загрузить клиентов: {ex.Message}";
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
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка поиска: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void UpdateClients(List<Client> clients)
    {
        Clients.Clear();

        foreach (var client in clients)
            Clients.Add(client);
    }
}
