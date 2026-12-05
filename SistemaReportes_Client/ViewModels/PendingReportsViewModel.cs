using System.Collections.ObjectModel;
using System.Windows.Input;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Models;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class PendingReportsViewModel : BaseViewModel
{
    private readonly MaintenanceApiService _api;
    private readonly ShellNavigationService _navigation;
    private bool _showAll;
    private ReportListItemDto? _selectedReport;

    public PendingReportsViewModel(MaintenanceApiService api, ShellNavigationService navigation)
    {
        _api = api;
        _navigation = navigation;
        Reports = [];
        LoadCommand = new AsyncRelayCommand(LoadAsync, () => IsNotBusy, SetError);
        OpenDetailCommand = new RelayCommand(OpenDetail, () => SelectedReport is not null);
        _ = LoadAsync();
    }

    public ObservableCollection<ReportListItemDto> Reports { get; }
    public bool ShowAll
    {
        get => _showAll;
        set
        {
            if (SetProperty(ref _showAll, value)) _ = LoadAsync();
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
            var items = ShowAll ? await _api.GetAllReportsAsync() : await _api.GetPendingReportsAsync();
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
