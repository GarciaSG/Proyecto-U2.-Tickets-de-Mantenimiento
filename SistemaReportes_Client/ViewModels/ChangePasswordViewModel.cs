using System.Windows.Input;
using SIstemaReportes_Core.DTOs;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class ChangePasswordViewModel : BaseViewModel
{
    private readonly AuthApiService _auth;
    private string _username = string.Empty;
    private string _temporaryPassword = string.Empty;
    private string _newPassword = string.Empty;
    private string _confirmPassword = string.Empty;
    private readonly ICommand _saveCommand;

    public ChangePasswordViewModel(AuthApiService auth)
    {
        _auth = auth;
        _saveCommand = new AsyncRelayCommand(SaveAsync, () => IsNotBusy, SetError);
    }

    public event Action<string>? Completed;
    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string TemporaryPassword { get => _temporaryPassword; set => SetProperty(ref _temporaryPassword, value); }
    public string NewPassword { get => _newPassword; set => SetProperty(ref _newPassword, value); }
    public string ConfirmPassword { get => _confirmPassword; set => SetProperty(ref _confirmPassword, value); }
    public ICommand SaveCommand => _saveCommand;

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
            await _auth.ChangePasswordAsync(new CambiarPasswordDTO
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
