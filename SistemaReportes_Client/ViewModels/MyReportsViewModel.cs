using System.Collections.ObjectModel;
using System.Windows.Input;
using SIstemaReportes_Core.Common.Enumms;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Models;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class ReportStateFilter
{
    public string Name { get; init; } = string.Empty;
    public EstadoReporte? Value { get; init; }
}

public sealed class MyReportsViewModel : BaseViewModel
{
    private readonly MaintenanceApiService _api;
    private readonly ShellNavigationService _navigation;
    private ReportStateFilter? _selectedFilter;
    private ReportListItemDto? _selectedReport;

    public MyReportsViewModel(MaintenanceApiService api, ShellNavigationService navigation)
    {
        _api = api;
        _navigation = navigation;
        Reports = [];
        Filters = [
            new() { Name = "Todos los estados", Value = null },
            new() { Name = "Pendiente", Value = EstadoReporte.Pendiente },
            new() { Name = "Resuelto", Value = EstadoReporte.Resuelto },
            new() { Name = "Cerrado", Value = EstadoReporte.Cerrado },
            new() { Name = "Reabierto", Value = EstadoReporte.Reabierto }
        ];
        _selectedFilter = Filters[0];
        LoadCommand = new AsyncRelayCommand(LoadAsync, () => IsNotBusy, SetError);
        OpenDetailCommand = new RelayCommand(OpenDetail, () => SelectedReport is not null);
        _ = LoadAsync();
    }

    public ObservableCollection<ReportListItemDto> Reports { get; }
    public ObservableCollection<ReportStateFilter> Filters { get; }
    public ReportStateFilter? SelectedFilter
    {
        get => _selectedFilter;
        set
        {
            if (SetProperty(ref _selectedFilter, value)) _ = LoadAsync();
        }
    }
    public ReportListItemDto? SelectedReport
    {
        get => _selectedReport;
        set
        {
            if (SetProperty(ref _selectedReport, value) && OpenDetailCommand is RelayCommand command)
                command.RaiseCanExecuteChanged();
        }
    }
    public ICommand LoadCommand { get; }
    public ICommand OpenDetailCommand { get; }

    private async Task LoadAsync()
    {
        IsBusy = true;
        ClearMessages();
        try
        {
            var items = await _api.GetMyReportsAsync(SelectedFilter?.Value);
            Reports.Clear();
            foreach (var item in items) Reports.Add(item);
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private void OpenDetail()
    {
        if (SelectedReport is not null) _navigation.OpenReport?.Invoke(SelectedReport.Id);
    }
}
