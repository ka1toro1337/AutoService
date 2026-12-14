
using System.Collections.ObjectModel;

namespace AutoService.WPF.Services.Notifications;

public interface INotificationService
{
    ObservableCollection<NotificationItem> Notifications { get; }

    void ShowSuccess(string message);
    void ShowError(string message);
    void ShowWarning(string message);
    void ShowInfo(string message);
}
