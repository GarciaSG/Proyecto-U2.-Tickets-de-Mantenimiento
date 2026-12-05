using System.Windows;

namespace SistemaReportes_Client.Services;

public interface IUserInteractionService
{
    bool Confirm(string title, string message);
}

public sealed class WpfUserInteractionService : IUserInteractionService
{
    public bool Confirm(string title, string message)
    {
        var owner = Application.Current?.MainWindow;
        var result = owner is null
            ? MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question)
            : MessageBox.Show(owner, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
        return result == MessageBoxResult.Yes;
    }
}
