using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SistemaReportes_Client.Helpers;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool isBusy;
    private string errorMessage = string.Empty;
    private string successMessage = string.Empty;

    public bool IsBusy
    {
        get => isBusy;
        set
        {
            if (SetProperty(ref isBusy, value))
            {
                OnPropertyChanged(nameof(IsNotBusy));
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public bool IsNotBusy => !IsBusy;

    public string ErrorMessage
    {
        get => errorMessage;
        set => SetProperty(ref errorMessage, value);
    }

    public string SuccessMessage
    {
        get => successMessage;
        set => SetProperty(ref successMessage, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void ClearMessages()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }

    protected void SetError(Exception exception)
    {
        ErrorMessage = exception is ApiException apiException
            ? apiException.UserMessage
            : exception.Message;
    }
}
