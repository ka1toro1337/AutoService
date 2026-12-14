
namespace AutoService.WPF.Services.Notifications;

public class NotificationItem
{
    public string Message { get; }
    public string Type { get; }

    public NotificationItem(string message, string type)
    {
        Message = message;
        Type = type;
    }
}
