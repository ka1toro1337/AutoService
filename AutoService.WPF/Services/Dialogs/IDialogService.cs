
namespace AutoService.WPF.Services.Dialogs;

public interface IDialogService
{
    bool Confirm(string message, string title);
    void ShowError(string message, string title);
}
