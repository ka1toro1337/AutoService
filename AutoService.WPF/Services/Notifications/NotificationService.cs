
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;

namespace AutoService.WPF.Services.Notifications;

public class NotificationService : INotificationService
{
    public ObservableCollection<NotificationItem> Notifications { get; }
        = new();

    public void ShowSuccess(string message)
    {
        Show(message, "Success");
    }

    public void ShowError(string message)
    {
        Show(message, "Error");
    }

    public void ShowWarning(string message)
    {
        Show(message, "Warning");
    }

    public void ShowInfo(string message)
    {
        Show(message, "Info");
    }

    private void Show(string message, string type)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        var dispatcher = Application.Current.Dispatcher;

        if (!dispatcher.CheckAccess())
        {
            dispatcher.BeginInvoke(() => Show(message, type));
            return;
        }

        var notification = new NotificationItem(message, type);

        Notifications.Add(notification);

        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(4)
        };

        timer.Tick += (_, _) =>
        {
            timer.Stop();
            Notifications.Remove(notification);
        };

        timer.Start();
    }
}
