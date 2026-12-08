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
    private readonly MaintenanceApiService api;
    private readonly ShellNavigationService navigation;
    private ReportStateFilter? selectedFilter;
    private ReportListItemDto? selectedReport;

    public MyReportsViewModel(MaintenanceApiService API, ShellNavigationService Navigation)
    {
        api = API;
        navigation = Navigation;
        Reports = [];
        Filters = [
            new() { Name = "Todos los estados", Value = null },
            new() { Name = "Pendiente", Value = EstadoReporte.Pendiente },
            new() { Name = "Resuelto", Value = EstadoReporte.Resuelto },
            new() { Name = "Cerrado", Value = EstadoReporte.Cerrado },
            new() { Name = "Reabierto", Value = EstadoReporte.Reabierto }
        ];
        selectedFilter = Filters[0];
        LoadCommand = new AsyncRelayCommand(LoadAsync, () => IsNotBusy, SetError);
        OpenDetailCommand = new RelayCommand(OpenDetail, () => SelectedReport is not null);
        _ = LoadAsync();
    }

    public ObservableCollection<ReportListItemDto> Reports { get; }
    public ObservableCollection<ReportStateFilter> Filters { get; }
    public ReportStateFilter? SelectedFilter
    {
        get => selectedFilter;
        set
        {
            if (SetProperty(ref selectedFilter, value)) _ = LoadAsync();
        }
    }
    public ReportListItemDto? SelectedReport
    {
        get => selectedReport;
        set
        {
            if (SetProperty(ref selectedReport, value) && OpenDetailCommand is RelayCommand command)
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
            var items = await api.GetMyReportsAsync(SelectedFilter?.Value);
            Reports.Clear();
            foreach (var item in items) Reports.Add(item);
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private void OpenDetail()
    {
        if (SelectedReport is not null) navigation.OpenReport?.Invoke(SelectedReport.Id);
    }
}
