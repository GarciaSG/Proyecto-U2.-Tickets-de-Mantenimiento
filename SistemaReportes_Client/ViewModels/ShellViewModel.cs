using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using SIstemaReportes_Core.Common.Enumms;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class ShellViewModel : BaseViewModel
{
    private readonly IServiceProvider services;
    private readonly SessionService session;
    private readonly ShellNavigationService navigation;
    private object? currentPage;
    private string pageTitle = string.Empty;
    private Func<object>? currentPageFactory;
    private Func<object>? returnPageFactory;

    public ShellViewModel(IServiceProvider Services, SessionService Session, ShellNavigationService Navigation)
    {
        services = Services;
        session = Session;
        navigation = Navigation;
        navigation.OpenReport = OpenReport;
        navigation.GoToMyReports = ShowMyReports;
        navigation.Back = GoBack;

        ShowDepartmentsCommand = new RelayCommand(ShowDepartments, () => IsPlaneacion);
        ShowCatalogsCommand = new RelayCommand(ShowCatalogs, () => IsPlaneacion);
        ShowSummaryCommand = new RelayCommand(ShowSummary, () => IsPlaneacion);
        ShowPendingCommand = new RelayCommand(ShowPendingReports, () => IsMantenimiento);
        ShowNewReportCommand = new RelayCommand(ShowNewReport, () => IsDepartamento);
        ShowMyReportsCommand = new RelayCommand(ShowMyReports, () => IsDepartamento);
        LogoutCommand = new RelayCommand(Logout);

        ShowHomePage();
    }

    public event Action? LogoutRequested;
    public string AccountName => session.CurrentAccount?.Name ?? string.Empty;
    public string RoleName => session.CurrentAccount?.Role ?? string.Empty;
    public bool IsPlaneacion => RoleName == nameof(TipoCuenta.Planeacion);
    public bool IsMantenimiento => RoleName == nameof(TipoCuenta.Mantenimiento);
    public bool IsDepartamento => RoleName == nameof(TipoCuenta.Departamento);

    public string PageTitle { get => pageTitle; private set => SetProperty(ref pageTitle, value); }
    public object? CurrentPage { get => currentPage; private set => SetProperty(ref currentPage, value); }

    public ICommand ShowDepartmentsCommand { get; }
    public ICommand ShowCatalogsCommand { get; }
    public ICommand ShowSummaryCommand { get; }
    public ICommand ShowPendingCommand { get; }
    public ICommand ShowNewReportCommand { get; }
    public ICommand ShowMyReportsCommand { get; }
    public ICommand LogoutCommand { get; }

    private void ShowHomePage()
    {
        if (IsPlaneacion) ShowDepartments();
        else if (IsMantenimiento) ShowPendingReports();
        else if (IsDepartamento) ShowMyReports();
        else Logout();
    }

    private void SetPage(string title, Func<object> factory)
    {
        if (IsBusy) return;
        currentPageFactory = factory;
        PageTitle = title;
        CurrentPage = factory();
    }

    private void ShowDepartments()
    {
        if (!IsPlaneacion) return;
        SetPage("Administración de departamentos", () => services.GetRequiredService<DepartmentsViewModel>());
    }

    private void ShowCatalogs()
    {
        if (!IsPlaneacion) return;
        SetPage("Tipos de problema y lugares", () => services.GetRequiredService<CatalogManagementViewModel>());
    }

    private void ShowSummary()
    {
        if (!IsPlaneacion) return;
        SetPage("Resumen mensual por tipo", () => services.GetRequiredService<MonthlySummaryViewModel>());
    }

    private void ShowPendingReports()
    {
        if (!IsMantenimiento) return;
        SetPage("Bandeja de mantenimiento", () => services.GetRequiredService<PendingReportsViewModel>());
    }

    private void ShowNewReport()
    {
        if (!IsDepartamento) return;
        SetPage("Registrar nuevo reporte", () => services.GetRequiredService<NewReportViewModel>());
    }

    private void ShowMyReports()
    {
        if (!IsDepartamento) return;
        SetPage("Mis reportes", () => services.GetRequiredService<MyReportsViewModel>());
    }

    private void OpenReport(int id)
    {
        if (!(IsMantenimiento || IsDepartamento)) return;
        returnPageFactory = currentPageFactory;
        var vm = services.GetRequiredService<ReportDetailViewModel>();
        vm.Initialize(id);
        PageTitle = $"Detalle del reporte #{id}";
        CurrentPage = vm;
    }

    private void GoBack()
    {
        if (returnPageFactory is not null)
        {
            currentPageFactory = returnPageFactory;
            CurrentPage = returnPageFactory();
            returnPageFactory = null;
            PageTitle = IsMantenimiento ? "Bandeja de mantenimiento" : "Mis reportes";
        }
        else
        {
            ShowHomePage();
        }
    }

    private void Logout()
    {
        session.ClearSession();
        LogoutRequested?.Invoke();
    }
}
