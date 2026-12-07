using System.Windows.Input;

namespace SistemaReportes_Client.Helpers;

public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> execute;
    private readonly Predicate<object?>? canExecute;

    public RelayCommand(Action execute, Func<bool>? CanExecute = null)
    {
        ArgumentNullException.ThrowIfNull(execute);
        this.execute = _ => execute();
        canExecute = CanExecute is null ? null : _ => CanExecute();
    }

    public RelayCommand(Action<object?> exec, Predicate<object?>? ce = null)
    {
        execute = exec ?? throw new ArgumentNullException(nameof(exec));
        canExecute = ce;
    }

    public bool CanExecute(object? parameter)
    {
        return canExecute?.Invoke(parameter) ?? true;
    }
    public void Execute(object? parameter)
    {
        execute(parameter);
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}
