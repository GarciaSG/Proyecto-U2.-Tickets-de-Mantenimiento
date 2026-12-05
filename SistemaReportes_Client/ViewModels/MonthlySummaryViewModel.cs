using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Models;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class MonthlySummaryViewModel : BaseViewModel
{
    private readonly MaintenanceApiService _api;
    private int _year = DateTime.Today.Year;
    private int _month = DateTime.Today.Month;
    private int _totalReports;

    public MonthlySummaryViewModel(MaintenanceApiService api)
    {
        _api = api;
        Results = [];
        var spanishCulture = CultureInfo.GetCultureInfo("es-MX");
        Months = Enumerable.Range(1, 12)
            .Select(m => new MonthOption(m, new DateTime(2000, m, 1).ToString("MMMM", spanishCulture)))
            .ToList();
        LoadCommand = new AsyncRelayCommand(LoadAsync, () => IsNotBusy, SetError);
        _ = LoadAsync();
    }

    public ObservableCollection<MonthlySummaryItemDto> Results { get; }
    public IReadOnlyList<MonthOption> Months { get; }
    public int Year { get => _year; set => SetProperty(ref _year, value); }
    public int Month { get => _month; set => SetProperty(ref _month, value); }
    public int TotalReports { get => _totalReports; private set => SetProperty(ref _totalReports, value); }
    public ICommand LoadCommand { get; }

    private async Task LoadAsync()
    {
        ClearMessages();
        if (Year < 1 || Year > 9999 || Month < 1 || Month > 12)
        { ErrorMessage = "Selecciona un año y mes válidos."; return; }
        IsBusy = true;
        try
        {
            var items = await _api.GetMonthlySummaryAsync(Year, Month);
            Results.Clear();
            foreach (var item in items) Results.Add(item);
            TotalReports = items.Sum(x => x.Total);
            if (items.Count == 0) SuccessMessage = "No hay reportes registrados para el mes seleccionado.";
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }
}

public sealed record MonthOption(int Value, string Name);
