using System.Windows.Input;

namespace SistemaReportes_Client.Helpers;

public sealed class AsyncRelayCommand : ICommand
{
    private readonly Func<object?, Task> execute;
    private readonly Predicate<object?>? canExecute;
    private readonly Action<Exception>? onError;
    private bool isExecuting;

    public AsyncRelayCommand(Func<Task> Execute, Func<bool>? CanExecute = null, Action<Exception>? OnError = null)
    {
        ArgumentNullException.ThrowIfNull(Execute);
        execute = _ => Execute();
        canExecute = CanExecute is null ? null : _ => CanExecute();
        onError = OnError;
    }

    public AsyncRelayCommand(Func<object?, Task> exec, Predicate<object?>? canExecute = null, Action<Exception>? onError = null)
    {
        execute = exec ?? throw new ArgumentNullException(nameof(exec));
        this.canExecute = canExecute;
        this.onError = onError;
    }

    public bool CanExecute(object? parameter) => !isExecuting && (canExecute?.Invoke(parameter) ?? true);

    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter)) return;

        isExecuting = true;
        RaiseCanExecuteChanged();
        try
        {
            await execute(parameter);
        }
        catch (Exception ex)
        {
            if (onError is not null) onError(ex);
            else System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            isExecuting = false;
            RaiseCanExecuteChanged();
        }
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}
