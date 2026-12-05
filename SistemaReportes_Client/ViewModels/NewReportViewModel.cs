using System.Collections.ObjectModel;
using System.Windows.Input;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Models;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class UrgencyOption
{
    public Urgencia Value { get; init; }
    public string Name { get; init; } = string.Empty;
}

public sealed class NewReportViewModel : BaseViewModel
{
    private readonly MaintenanceApiService _api;
    private readonly ShellNavigationService _navigation;
    private readonly SessionService _session;
    private string _description = string.Empty;
    private CatalogItemDto? _selectedProblemType;
    private CatalogItemDto? _selectedPlace;
    private UrgencyOption? _selectedUrgency;

    public NewReportViewModel(MaintenanceApiService api, ShellNavigationService navigation, SessionService session)
    {
        _api = api;
        _navigation = navigation;
        _session = session;
        ProblemTypes = [];
        Places = [];
        Urgencies = [
            new() { Value = Urgencia.Baja, Name = "Baja" },
            new() { Value = Urgencia.Media, Name = "Media" },
            new() { Value = Urgencia.Alta, Name = "Alta" }
        ];
        SelectedUrgency = Urgencies[1];
        SaveCommand = new AsyncRelayCommand(SaveAsync, () => IsNotBusy, SetError);
        _ = LoadCatalogsAsync();
    }

    public ObservableCollection<CatalogItemDto> ProblemTypes { get; }
    public ObservableCollection<CatalogItemDto> Places { get; }
    public string DepartmentName => _session.CurrentAccount?.Name ?? string.Empty;
    public ObservableCollection<UrgencyOption> Urgencies { get; }
    public string Description { get => _description; set => SetProperty(ref _description, value); }
    public CatalogItemDto? SelectedProblemType { get => _selectedProblemType; set => SetProperty(ref _selectedProblemType, value); }
    public CatalogItemDto? SelectedPlace { get => _selectedPlace; set => SetProperty(ref _selectedPlace, value); }
    public UrgencyOption? SelectedUrgency { get => _selectedUrgency; set => SetProperty(ref _selectedUrgency, value); }
    public ICommand SaveCommand { get; }

    private async Task LoadCatalogsAsync()
    {
        IsBusy = true;
        try
        {
            var typesTask = _api.GetProblemTypesAsync();
            var placesTask = _api.GetPlacesAsync();
            await Task.WhenAll(typesTask, placesTask);
            ProblemTypes.Clear();
            foreach (var item in typesTask.Result.Where(x => x.Activo)) ProblemTypes.Add(item);
            Places.Clear();
            foreach (var item in placesTask.Result.Where(x => x.Activo)) Places.Add(item);
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task SaveAsync()
    {
        ClearMessages();
        if (string.IsNullOrWhiteSpace(Description) || SelectedProblemType is null || SelectedPlace is null || SelectedUrgency is null)
        {
            ErrorMessage = "Completa la descripción, el tipo de problema, el lugar y la urgencia.";
            return;
        }
        if (Description.Trim().Length > 500)
        {
            ErrorMessage = "La descripción no puede superar los 500 caracteres.";
            return;
        }

        IsBusy = true;
        try
        {
            var created = await _api.CreateReportAsync(new CreateReporteDTO
            {
                Descripcion = Description.Trim(),
                IdTipoProblema = SelectedProblemType.Id,
                IdLugar = SelectedPlace.Id,
                Urgencia = SelectedUrgency.Value
            });
            SuccessMessage = $"Reporte #{created.Id} registrado correctamente.";
            Description = string.Empty;
            SelectedProblemType = null;
            SelectedPlace = null;
            SelectedUrgency = Urgencies[1];
            _navigation.GoToMyReports?.Invoke();
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }
}
