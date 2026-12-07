using System.Windows.Input;
using SIstemaReportes_Core.DTOs;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class LoginViewModel : BaseViewModel
{
    private readonly AuthApiService auth;
    private readonly SessionService session;
    private string username = string.Empty;
    private string password = string.Empty;
    private string informationMessage = string.Empty;

    public LoginViewModel(AuthApiService auth, SessionService session)
    {
        this.auth = auth;
        this.session = session;
        LoginCommand = new AsyncRelayCommand(LoginAsync, () => IsNotBusy, SetError);
    }

    public event Action? LoginSucceeded;
    public event Action<string, string>? PasswordChangeRequired;

    public string Username { get => username; set => SetProperty(ref username, value); }
    public string Password { get => password; set => SetProperty(ref password, value); }
    public string InformationMessage { get => informationMessage; set => SetProperty(ref informationMessage, value); }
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
            var response = await auth.LoginAsync(new LoginDTO { User = Username.Trim(), Password = Password });
            if (response.DebeCambiarPassword)
            {
                session.ClearSession();
                PasswordChangeRequired?.Invoke(Username.Trim(), Password);
                Password = string.Empty;
                return;
            }

            session.SetTokens(response);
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
