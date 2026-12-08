using System.Collections.ObjectModel;
using System.Windows.Input;
using SIstemaReportes_Core.DTOs;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Models;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class DepartmentsViewModel : BaseViewModel
{
    private readonly MaintenanceApiService API;
    private DepartmentDto? _selectedDepartment;
    private string newName = string.Empty;
    private string newPassword = string.Empty;
    private string confirmNewPassword = string.Empty;
    private string resetPassword = string.Empty;
    private string confirmResetPassword = string.Empty;

    public DepartmentsViewModel(MaintenanceApiService api)
    {
        API = api;
        Departments = [];
        LoadCommand = new AsyncRelayCommand(LoadAsync, () => IsNotBusy, SetError);
        CreateCommand = new AsyncRelayCommand(CreateAsync, () => IsNotBusy, SetError);
        ToggleActiveCommand = new AsyncRelayCommand(ToggleActiveAsync, () => IsNotBusy && SelectedDepartment is not null, SetError);
        ResetPasswordCommand = new AsyncRelayCommand(ResetPasswordAsync, () => IsNotBusy && SelectedDepartment is not null, SetError);
        _ = LoadAsync();
    }

    public ObservableCollection<DepartmentDto> Departments { get; }
    public DepartmentDto? SelectedDepartment
    {
        get => _selectedDepartment;
        set
        {
            if (SetProperty(ref _selectedDepartment, value))
            {
                (ToggleActiveCommand as AsyncRelayCommand)?.RaiseCanExecuteChanged();
                (ResetPasswordCommand as AsyncRelayCommand)?.RaiseCanExecuteChanged();
            }
        }
    }
    public string NewName { get => newName; set => SetProperty(ref newName, value); }
    public string NewPassword { get => newPassword; set => SetProperty(ref newPassword, value); }
    public string ConfirmNewPassword { get => confirmNewPassword; set => SetProperty(ref confirmNewPassword, value); }
    public string ResetPassword { get => resetPassword; set => SetProperty(ref resetPassword, value); }
    public string ConfirmResetPassword { get => confirmResetPassword; set => SetProperty(ref confirmResetPassword, value); }
    public ICommand LoadCommand { get; }
    public ICommand CreateCommand { get; }
    public ICommand ToggleActiveCommand { get; }
    public ICommand ResetPasswordCommand { get; }

    private async Task LoadAsync()
    {
        IsBusy = true;
        ClearMessages();
        try
        {
            var result = await API.GetDepartmentsAsync();
            Departments.Clear();
            foreach (var item in result) Departments.Add(item);
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task CreateAsync()
    {
        ClearMessages();
        if (string.IsNullOrWhiteSpace(NewName) || string.IsNullOrWhiteSpace(NewPassword) || string.IsNullOrWhiteSpace(ConfirmNewPassword))
        { ErrorMessage = "Completa el nombre del departamento y su contraseña inicial."; return; }
        if (NewPassword.Length < 8) { ErrorMessage = "La contraseña debe tener al menos 8 caracteres."; return; }
        if (!string.Equals(NewPassword, ConfirmNewPassword, StringComparison.Ordinal)) { ErrorMessage = "Las contraseñas no coinciden."; return; }

        IsBusy = true;
        try
        {
            await API.CreateDepartmentAsync(new CreateDepartamentoDTO
            {
                Identificador = NewName.Trim(), Password = NewPassword, ConfirmPassword = ConfirmNewPassword
            });
            NewName = NewPassword = ConfirmNewPassword = string.Empty;
            SuccessMessage = "Departamento creado. Deberá cambiar su contraseña en el primer acceso.";
            await LoadAsync();
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task ToggleActiveAsync()
    {
        if (SelectedDepartment is null) return;
        IsBusy = true;
        ClearMessages();
        try
        {
            var newState = !SelectedDepartment.Activo;
            await API.SetDepartmentActiveAsync(SelectedDepartment.Id, newState);
            SuccessMessage = newState ? "Departamento activado." : "Departamento desactivado.";
            await LoadAsync();
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task ResetPasswordAsync()
    {
        if (SelectedDepartment is null) return;
        ClearMessages();
        if (string.IsNullOrWhiteSpace(ResetPassword) || string.IsNullOrWhiteSpace(ConfirmResetPassword))
        { ErrorMessage = "Escribe y confirma la contraseña temporal."; return; }
        if (ResetPassword.Length < 8) { ErrorMessage = "La contraseña debe tener al menos 8 caracteres."; return; }
        if (!string.Equals(ResetPassword, ConfirmResetPassword, StringComparison.Ordinal))
        { ErrorMessage = "Las contraseñas no coinciden."; return; }

        IsBusy = true;
        try
        {
            await API.ResetDepartmentPasswordAsync(SelectedDepartment.Id, new RestablecerPasswordDTO
            {
                PasswordTemporal = ResetPassword, ConfirmPassword = ConfirmResetPassword
            });
            ResetPassword = ConfirmResetPassword = string.Empty;
            SuccessMessage = "Contraseña restablecida. El departamento deberá cambiarla al entrar.";
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }
}
