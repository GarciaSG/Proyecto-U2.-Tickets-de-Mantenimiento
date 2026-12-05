using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class MainWindowViewModel : BaseViewModel
{
    private readonly IServiceProvider _services;
    private readonly AuthApiService _auth;
    private readonly SessionService _session;
    private object? _currentViewModel;
    private bool _initialized;

    public MainWindowViewModel(IServiceProvider services, AuthApiService auth, SessionService session)
    {
        _services = services;
        _auth = auth;
        _session = session;
        _session.SessionExpired += OnSessionExpired;
    }

    public object? CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;

        var startupLogin = CreateLoginViewModel();
        startupLogin.InformationMessage = "Comprobando si existe una sesión guardada...";
        startupLogin.IsBusy = true;
        CurrentViewModel = startupLogin;

        try
        {
            if (await _auth.TryRestoreSessionAsync())
            {
                ShowShell();
            }
            else
            {
                startupLogin.InformationMessage = "Inicia sesión con la cuenta de tu departamento.";
                startupLogin.IsBusy = false;
            }
        }
        catch (Exception ex)
        {
            _session.ClearSession();
            startupLogin.InformationMessage = "No se pudo restaurar la sesión. Inicia sesión nuevamente.";
            startupLogin.IsBusy = false;
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private LoginViewModel CreateLoginViewModel()
    {
        var vm = _services.GetRequiredService<LoginViewModel>();
        vm.LoginSucceeded += ShowShell;
        vm.PasswordChangeRequired += ShowChangePassword;
        return vm;
    }

    private void ShowLogin(string? username = null, string? information = null)
    {
        var vm = CreateLoginViewModel();
        vm.Username = username ?? string.Empty;
        vm.InformationMessage = information ?? string.Empty;
        CurrentViewModel = vm;
    }

    private void ShowChangePassword(string username, string temporaryPassword)
    {
        var vm = _services.GetRequiredService<ChangePasswordViewModel>();
        vm.Initialize(username, temporaryPassword);
        vm.Completed += changedUser => ShowLogin(changedUser, "Contraseña actualizada. Inicia sesión con la nueva contraseña.");
        CurrentViewModel = vm;
    }

    private void ShowShell()
    {
        var vm = _services.GetRequiredService<ShellViewModel>();
        vm.LogoutRequested += () => ShowLogin(information: "Sesión cerrada.");
        CurrentViewModel = vm;
    }

    private void OnSessionExpired(object? sender, EventArgs e)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null) return;
        dispatcher.BeginInvoke(new Action(() =>
        {
            if (CurrentViewModel is not LoginViewModel)
                ShowLogin(information: "Tu sesión expiró o fue revocada. Inicia sesión nuevamente.");
        }));
    }
}
