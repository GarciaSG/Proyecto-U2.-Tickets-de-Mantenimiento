using System.Collections.ObjectModel;
using System.Windows.Input;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Models;
using SistemaReportes_Client.Services;

namespace SistemaReportes_Client.ViewModels;

public sealed class ReportDetailViewModel : BaseViewModel
{
    private readonly MaintenanceApiService api;
    private readonly SessionService session;
    private readonly ShellNavigationService navigation;
    private readonly IUserInteractionService interaction;
    private ReportDetailDto? report;
    private string commentText = string.Empty;
    private UrgencyOption? selectedUrgency;
    private int reportId;

    public ReportDetailViewModel(MaintenanceApiService API, SessionService Session, ShellNavigationService Navigation, IUserInteractionService Interaction)
    {
        api = API;
        session = Session;
        navigation = Navigation;
        interaction = Interaction;
        Urgencies = [
            new() { Value = Urgencia.Baja, Name = "Baja" },
            new() { Value = Urgencia.Media, Name = "Media" },
            new() { Value = Urgencia.Alta, Name = "Alta" }
        ];
        RefreshCommand = new AsyncRelayCommand(LoadAsync, () => IsNotBusy, SetError);
        AddCommentCommand = new AsyncRelayCommand(AddCommentAsync, () => IsNotBusy, SetError);
        ResolveCommand = new AsyncRelayCommand(ResolveAsync, () => IsNotBusy, SetError);
        CloseCommand = new AsyncRelayCommand(CloseAsync, () => IsNotBusy, SetError);
        ReopenCommand = new AsyncRelayCommand(ReopenAsync, () => IsNotBusy, SetError);
        ChangeUrgencyCommand = new AsyncRelayCommand(ChangeUrgencyAsync, () => IsNotBusy, SetError);
        BackCommand = new RelayCommand(() => navigation.Back?.Invoke());
    }

    public ReportDetailDto? Report { get => report; private set => SetProperty(ref report, value); }
    public ObservableCollection<UrgencyOption> Urgencies { get; }
    public string CommentText { get => commentText; set => SetProperty(ref commentText, value); }
    public UrgencyOption? SelectedUrgency { get => selectedUrgency; set => SetProperty(ref selectedUrgency, value); }
    public bool IsMaintenance => session.CurrentAccount?.Role == nameof(TipoCuenta.Mantenimiento);
    public bool IsDepartment => session.CurrentAccount?.Role == nameof(TipoCuenta.Departamento);
    public bool CanResolve => IsMaintenance && (Report?.Estado == (int)EstadoReporte.Pendiente || Report?.Estado == (int)EstadoReporte.Reabierto);
    public bool CanConfirmOrReopen => IsDepartment && Report?.Estado == (int)EstadoReporte.Resuelto;
    public bool CanComment => IsMaintenance || IsDepartment;
    public ICommand RefreshCommand { get; }
    public ICommand AddCommentCommand { get; }
    public ICommand ResolveCommand { get; }
    public ICommand CloseCommand { get; }
    public ICommand ReopenCommand { get; }
    public ICommand ChangeUrgencyCommand { get; }
    public ICommand BackCommand { get; }

    public void Initialize(int reportId)
    {
        this.reportId = reportId;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (reportId <= 0) return;
        IsBusy = true;
        ClearMessages();
        try
        {
            var loadedReport = await api.GetReportDetailAsync(reportId);
            Report = loadedReport;
            SelectedUrgency = Urgencies.FirstOrDefault(x => (int)x.Value == loadedReport.Urgencia);
            OnPropertyChanged(nameof(CanResolve));
            OnPropertyChanged(nameof(CanConfirmOrReopen));
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task AddCommentAsync()
    {
        ClearMessages();
        if (string.IsNullOrWhiteSpace(CommentText)) { ErrorMessage = "Escribe un comentario."; return; }
        if (CommentText.Trim().Length > 500) { ErrorMessage = "El comentario no puede superar 500 caracteres."; return; }
        IsBusy = true;
        try
        {
            await api.AddCommentAsync(reportId, new CreateComentarioDTO { Texto = CommentText.Trim() });
            CommentText = string.Empty;
            await LoadAsync();
            SuccessMessage = "Comentario agregado.";
        }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task ResolveAsync()
    {
        IsBusy = true;
        ClearMessages();
        try { await api.ResolveReportAsync(reportId); await LoadAsync(); SuccessMessage = "Reporte marcado como resuelto."; }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task CloseAsync()
    {
        if (!interaction.Confirm("Confirmar cierre", "¿Confirmas que el trabajo quedó terminado y deseas cerrar definitivamente este reporte?"))
            return;

        IsBusy = true;
        ClearMessages();
        try { await api.CloseReportAsync(reportId); await LoadAsync(); SuccessMessage = "Cierre confirmado."; }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task ReopenAsync()
    {
        if (!interaction.Confirm("Reabrir reporte", "¿El problema continúa y deseas reabrir este reporte?"))
            return;

        IsBusy = true;
        ClearMessages();
        try { await api.ReopenReportAsync(reportId); await LoadAsync(); SuccessMessage = "Reporte reabierto."; }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task ChangeUrgencyAsync()
    {
        if (SelectedUrgency is null) { ErrorMessage = "Selecciona una urgencia."; return; }
        IsBusy = true;
        ClearMessages();
        try { await api.ChangeUrgencyAsync(reportId, SelectedUrgency.Value); await LoadAsync(); SuccessMessage = "Urgencia actualizada."; }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }
}
