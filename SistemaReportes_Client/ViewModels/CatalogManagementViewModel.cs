using System.Collections.ObjectModel;
using System.Windows.Input;
using SIstemaReportes_Core.DTOs;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Models;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class CatalogManagementViewModel : BaseViewModel
{
    private readonly MaintenanceApiService _api;
    private string _selectedCatalog = "Tipos de problema";
    private string _newName = string.Empty;
    private string _editName = string.Empty;
    private CatalogItemDto? _selectedItem;

    public CatalogManagementViewModel(MaintenanceApiService api)
    {
        _api = api;
        CatalogOptions = ["Tipos de problema", "Lugares"];
        Items = [];
        LoadCommand = new AsyncRelayCommand(LoadAsync, () => IsNotBusy, SetError);
        AddCommand = new AsyncRelayCommand(AddAsync, () => IsNotBusy, SetError);
        UpdateCommand = new AsyncRelayCommand(UpdateAsync, () => IsNotBusy && SelectedItem is not null, SetError);
        ToggleActiveCommand = new AsyncRelayCommand(ToggleActiveAsync, () => IsNotBusy && SelectedItem is not null, SetError);
        _ = LoadAsync();
    }

    public ObservableCollection<string> CatalogOptions { get; }
    public ObservableCollection<CatalogItemDto> Items { get; }
    public string SelectedCatalog
    {
        get => _selectedCatalog;
        set { if (SetProperty(ref _selectedCatalog, value)) _ = LoadAsync(); }
    }
    public string NewName { get => _newName; set => SetProperty(ref _newName, value); }
    public string EditName { get => _editName; set => SetProperty(ref _editName, value); }
    public CatalogItemDto? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (SetProperty(ref _selectedItem, value))
            {
                EditName = value?.Nombre ?? string.Empty;
                (UpdateCommand as AsyncRelayCommand)?.RaiseCanExecuteChanged();
                (ToggleActiveCommand as AsyncRelayCommand)?.RaiseCanExecuteChanged();
            }
        }
    }
    public string ActiveCatalogLabel => SelectedCatalog == "Lugares" ? "lugar" : "tipo de problema";
    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand ToggleActiveCommand { get; }

    private async Task LoadAsync()
    {
        IsBusy = true;
        ClearMessages();
        try
        {
            var result = SelectedCatalog == "Lugares"
                ? await _api.GetPlacesAsync()
                : await _api.GetProblemTypesAsync();
            Items.Clear();
            foreach (var item in result) Items.Add(item);
            OnPropertyChanged(nameof(ActiveCatalogLabel));
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task AddAsync()
    {
        ClearMessages();
        if (string.IsNullOrWhiteSpace(NewName)) { ErrorMessage = "Escribe un nombre para el catálogo."; return; }
        if (NewName.Trim().Length > 120) { ErrorMessage = "El nombre no puede superar 120 caracteres."; return; }
        IsBusy = true;
        try
        {
            if (SelectedCatalog == "Lugares")
                await _api.CreatePlaceAsync(new CreateLugarDTO { Nombre = NewName.Trim() });
            else
                await _api.CreateProblemTypeAsync(new CreateTipoProblemaDTO { Nombre = NewName.Trim() });
            NewName = string.Empty;
            SuccessMessage = "Elemento agregado al catálogo.";
            await LoadAsync();
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task UpdateAsync()
    {
        if (SelectedItem is null) return;
        ClearMessages();
        if (string.IsNullOrWhiteSpace(EditName)) { ErrorMessage = "Escribe el nuevo nombre."; return; }
        IsBusy = true;
        try
        {
            if (SelectedCatalog == "Lugares")
                await _api.UpdatePlaceAsync(SelectedItem.Id, new CreateLugarDTO { Nombre = EditName.Trim() });
            else
                await _api.UpdateProblemTypeAsync(SelectedItem.Id, new CreateTipoProblemaDTO { Nombre = EditName.Trim() });
            SuccessMessage = "Catálogo actualizado.";
            await LoadAsync();
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task ToggleActiveAsync()
    {
        if (SelectedItem is null) return;
        IsBusy = true;
        ClearMessages();
        try
        {
            var active = !SelectedItem.Activo;
            if (SelectedCatalog == "Lugares")
                await _api.SetPlaceActiveAsync(SelectedItem.Id, active);
            else
                await _api.SetProblemTypeActiveAsync(SelectedItem.Id, active);
            SuccessMessage = active ? "Elemento activado." : "Elemento desactivado.";
            await LoadAsync();
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }
}
