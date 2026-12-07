using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Services;
using SIstemaReportes_Core.DTOs;
using System.Windows.Input;

namespace SistemaReportes_Client.ViewModels;

public sealed class ChangePasswordViewModel : BaseViewModel
{
    private readonly AuthApiService auth;
    private string username = string.Empty;
    private string temporaryPassword = string.Empty;
    private string newPassword = string.Empty;
    private string confirmPassword = string.Empty;
    private readonly ICommand saveCommand;

    public ChangePasswordViewModel(AuthApiService auth)
    {
        this.auth = auth;
        saveCommand = new AsyncRelayCommand(SaveAsync, () => IsNotBusy, SetError);
    }

    public event Action<string>? Completed;
    public string Username { get => username; set => SetProperty(ref username, value); }
    public string TemporaryPassword { get => temporaryPassword; set => SetProperty(ref temporaryPassword, value); }
    public string NewPassword { get => newPassword; set => SetProperty(ref newPassword, value); }
    public string ConfirmPassword { get => confirmPassword; set => SetProperty(ref confirmPassword, value); }
    public ICommand SaveCommand => saveCommand;

    public void Initialize(string username, string temporaryPassword)
    {
        Username = username;
        TemporaryPassword = temporaryPassword;
        NewPassword = string.Empty;
        ConfirmPassword = string.Empty;
        ClearMessages();
    }

    private async Task SaveAsync()
    {
        ClearMessages();
        if (string.IsNullOrWhiteSpace(NewPassword) || string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            ErrorMessage = "Completa la nueva contraseña y su confirmación.";
            return;
        }
        if (!string.Equals(NewPassword, ConfirmPassword, StringComparison.Ordinal))
        {
            ErrorMessage = "La nueva contraseña y su confirmación no coinciden.";
            return;
        }
        if (NewPassword.Length < 8)
        {
            ErrorMessage = "La nueva contraseña debe tener al menos 8 caracteres.";
            return;
        }

        IsBusy = true;
        try
        {
            await auth.ChangePasswordAsync(new CambiarPasswordDTO
            {
                User = Username,
                PasswordTemporal = TemporaryPassword,
                PasswordNueva = NewPassword,
                ConfirmPassword = ConfirmPassword
            });
            SuccessMessage = "Contraseña actualizada. Inicia sesión con tu nueva contraseña.";
            TemporaryPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
            Completed?.Invoke(Username);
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
