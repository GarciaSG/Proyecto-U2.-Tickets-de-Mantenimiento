using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using SIstemaReportes_Core.Common.Enumms;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class ShellViewModel : BaseViewModel
{
    private readonly IServiceProvider _services;
    private readonly SessionService _session;
    private readonly ShellNavigationService _navigation;
    private object? _currentPage;
    private string _pageTitle = string.Empty;
    private Func<object>? _currentPageFactory;
    private Func<object>? _returnPageFactory;

    public ShellViewModel(IServiceProvider services, SessionService session, ShellNavigationService navigation)
    {
        _services = services;
        _session = session;
        _navigation = navigation;
        _navigation.OpenReport = OpenReport;
        _navigation.GoToMyReports = ShowMyReports;
        _navigation.Back = GoBack;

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
    public string AccountName => _session.CurrentAccount?.Name ?? string.Empty;
    public string RoleName => _session.CurrentAccount?.Role ?? string.Empty;
    public bool IsPlaneacion => RoleName == nameof(TipoCuenta.Planeacion);
    public bool IsMantenimiento => RoleName == nameof(TipoCuenta.Mantenimiento);
    public bool IsDepartamento => RoleName == nameof(TipoCuenta.Departamento);

    public string PageTitle { get => _pageTitle; private set => SetProperty(ref _pageTitle, value); }
    public object? CurrentPage { get => _currentPage; private set => SetProperty(ref _currentPage, value); }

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
        _currentPageFactory = factory;
        PageTitle = title;
        CurrentPage = factory();
    }

    private void ShowDepartments()
    {
        if (!IsPlaneacion) return;
        SetPage("Administración de departamentos", () => _services.GetRequiredService<DepartmentsViewModel>());
    }

    private void ShowCatalogs()
    {
        if (!IsPlaneacion) return;
        SetPage("Tipos de problema y lugares", () => _services.GetRequiredService<CatalogManagementViewModel>());
    }

    private void ShowSummary()
    {
        if (!IsPlaneacion) return;
        SetPage("Resumen mensual por tipo", () => _services.GetRequiredService<MonthlySummaryViewModel>());
    }

    private void ShowPendingReports()
    {
        if (!IsMantenimiento) return;
        SetPage("Bandeja de mantenimiento", () => _services.GetRequiredService<PendingReportsViewModel>());
    }

    private void ShowNewReport()
    {
        if (!IsDepartamento) return;
        SetPage("Registrar nuevo reporte", () => _services.GetRequiredService<NewReportViewModel>());
    }

    private void ShowMyReports()
    {
        if (!IsDepartamento) return;
        SetPage("Mis reportes", () => _services.GetRequiredService<MyReportsViewModel>());
    }

    private void OpenReport(int id)
    {
        if (!(IsMantenimiento || IsDepartamento)) return;
        _returnPageFactory = _currentPageFactory;
        var vm = _services.GetRequiredService<ReportDetailViewModel>();
        vm.Initialize(id);
        PageTitle = $"Detalle del reporte #{id}";
        CurrentPage = vm;
    }

    private void GoBack()
    {
        if (_returnPageFactory is not null)
        {
            _currentPageFactory = _returnPageFactory;
            CurrentPage = _returnPageFactory();
            _returnPageFactory = null;
            PageTitle = IsMantenimiento ? "Bandeja de mantenimiento" : "Mis reportes";
        }
        else
        {
            ShowHomePage();
        }
    }

    private void Logout()
    {
        _session.ClearSession();
        LogoutRequested?.Invoke();
    }
}
