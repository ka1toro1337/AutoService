
using AutoService.Core.Models;
using AutoService.Core.Services.Interfaces;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AutoService.WPF.ViewModels.Masters;

public partial class MasterEditViewModel : ViewModelBase
{
    private readonly IMasterService _masterService;
    private readonly INotificationService _notificationService;
    private readonly Master? _originalMaster;

    [ObservableProperty]
    private string _lastName = string.Empty;

    [ObservableProperty]
    private string _firstName = string.Empty;

    [ObservableProperty]
    private string _specialization = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public bool IsEditMode => _originalMaster is not null;

    public string WindowTitle => IsEditMode
        ? "Редактирование мастера"
        : "Добавление мастера";

    public event Action<bool>? CloseRequested;

    // Добавление
    public MasterEditViewModel(
        IMasterService masterService,
        INotificationService notificationService)
    {
        _masterService = masterService;
        _notificationService = notificationService;
    }

    // Редактирование
    public MasterEditViewModel(
        IMasterService masterService,
        INotificationService notificationService,
        Master master)
        : this(masterService, notificationService)
    {
        _originalMaster = master;

        LastName = master.LastName;
        FirstName = master.FirstName;
        Specialization = master.Specialization;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ErrorMessage = string.Empty;

        var master = new Master
        {
            Id = _originalMaster?.Id ?? 0,
            LastName = LastName.Trim(),
            FirstName = FirstName.Trim(),
            Specialization = Specialization.Trim()
        };

        try
        {
            if (_originalMaster is null)
            {
                await _masterService.AddAsync(master);

                _notificationService.ShowSuccess(
                    "Мастер успешно добавлен.");
            }
            else
            {
                await _masterService.UpdateAsync(master);

                _notificationService.ShowSuccess(
                    "Данные мастера успешно обновлены.");
            }

            CloseRequested?.Invoke(true);
        }
        catch (Exception ex)
        {
            _notificationService.ShowError(
                $"Не удалось сохранить мастера: {ex.Message}");
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseRequested?.Invoke(false);
    }
}
