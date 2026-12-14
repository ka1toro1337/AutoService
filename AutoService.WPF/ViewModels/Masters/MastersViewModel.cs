
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Dialogs;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.ViewModels.Base;
using AutoService.WPF.Views.Masters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;

namespace AutoService.WPF.ViewModels.Masters;

public partial class MastersViewModel : ViewModelBase
{
    private readonly IMasterService _masterService;
    private readonly IDialogService _dialogService;
    private readonly INotificationService _notificationService;

    private bool _hasLoaded;

    public ObservableCollection<Master> Masters { get; } = new();

    [ObservableProperty]
    private Master? _selectedMaster;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public MastersViewModel(
        IMasterService masterService,
        IDialogService dialogService,
        INotificationService notificationService)
    {
        _masterService = masterService;
        _dialogService = dialogService;
        _notificationService = notificationService;
    }

    partial void OnSelectedMasterChanged(Master? value)
    {
        EditMasterCommand.NotifyCanExecuteChanged();
        DeleteMasterCommand.NotifyCanExecuteChanged();
    }

    private bool CanEditMaster()
    {
        return SelectedMaster is not null;
    }

    private bool CanDeleteMaster()
    {
        return SelectedMaster is not null;
    }

    [RelayCommand]
    private async Task LoadMastersAsync()
    {
        if (IsLoading || _hasLoaded)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var masters = await _masterService.GetAllAsync();

            UpdateMasters(masters);
            _hasLoaded = true;
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось загрузить мастеров: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddMasterAsync()
    {
        var viewModel = new MasterEditViewModel(
            _masterService,
            _notificationService);

        var window = new MasterEditWindow(viewModel)
        {
            Owner = Application.Current.MainWindow
        };

        if (window.ShowDialog() == true)
            await LoadMastersAsync();
    }

    [RelayCommand(CanExecute = nameof(CanEditMaster))]
    private async Task EditMasterAsync()
    {
        if (SelectedMaster is null)
            return;

        try
        {
            var master = await _masterService.GetByIdAsync(
                SelectedMaster.Id);

            if (master is null)
            {
                _notificationService.ShowWarning(
                    "Мастер не найден.");

                return;
            }

            var viewModel = new MasterEditViewModel(
                _masterService,
                _notificationService,
                master);

            var window = new MasterEditWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
                await LoadMastersAsync();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось открыть мастера: {ex.Message}");
        }
    }

    [RelayCommand(CanExecute = nameof(CanDeleteMaster))]
    private async Task DeleteMasterAsync()
    {
        if (SelectedMaster is null)
            return;

        bool confirmed = _dialogService.Confirm(
            $"Удалить мастера {SelectedMaster.LastName} " +
            $"{SelectedMaster.FirstName}?",
            "Подтверждение удаления");

        if (!confirmed)
            return;

        try
        {
            await _masterService.DeleteAsync(SelectedMaster.Id);

            SelectedMaster = null;

            _notificationService.ShowSuccess(
                "Мастер успешно удалён.");

            await LoadMastersAsync();
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось удалить мастера: {ex.Message}");
        }
    }

    private void UpdateMasters(List<Master> masters)
    {
        Masters.Clear();

        foreach (var master in masters)
            Masters.Add(master);

        SelectedMaster = null;
    }
}
