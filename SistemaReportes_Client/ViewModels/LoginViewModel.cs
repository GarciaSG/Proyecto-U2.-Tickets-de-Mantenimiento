using System.Windows.Input;
using SIstemaReportes_Core.DTOs;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class LoginViewModel : BaseViewModel
{
    private readonly AuthApiService _auth;
    private readonly SessionService _session;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _informationMessage = string.Empty;

    public LoginViewModel(AuthApiService auth, SessionService session)
    {
        _auth = auth;
        _session = session;
        LoginCommand = new AsyncRelayCommand(LoginAsync, () => IsNotBusy, SetError);
    }

    public event Action? LoginSucceeded;
    public event Action<string, string>? PasswordChangeRequired;

    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public string InformationMessage { get => _informationMessage; set => SetProperty(ref _informationMessage, value); }
    public ICommand LoginCommand { get; }

    private async Task LoginAsync()
    {
        ClearMessages();
        InformationMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Escribe tu cuenta y contraseña.";
            return;
        }

        IsBusy = true;
        try
        {
            var response = await _auth.LoginAsync(new LoginDTO { User = Username.Trim(), Password = Password });
            if (response.DebeCambiarPassword)
            {
                _session.ClearSession();
                PasswordChangeRequired?.Invoke(Username.Trim(), Password);
                Password = string.Empty;
                return;
            }

            _session.SetTokens(response);
            Password = string.Empty;
            LoginSucceeded?.Invoke();
        }
        catch (Exception ex)
        {
            SetError(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
