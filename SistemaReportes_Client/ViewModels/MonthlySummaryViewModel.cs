using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Models;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class MonthlySummaryViewModel : BaseViewModel
{
    private readonly MaintenanceApiService API;
    private int year = DateTime.Today.Year;
    private int month = DateTime.Today.Month;
    private int totalReports;

    public MonthlySummaryViewModel(MaintenanceApiService api)
    {
        API = api;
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
    public int Year { get => year; set => SetProperty(ref year, value); }
    public int Month { get => month; set => SetProperty(ref month, value); }
    public int TotalReports { get => totalReports; private set => SetProperty(ref totalReports, value); }
    public ICommand LoadCommand { get; }

    private async Task LoadAsync()
    {
        ClearMessages();
        if (Year < 1 || Year > 9999 || Month < 1 || Month > 12)
        { ErrorMessage = "Selecciona un año y mes válidos."; return; }
        IsBusy = true;
        try
        {
            var items = await API.GetMonthlySummaryAsync(Year, Month);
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
