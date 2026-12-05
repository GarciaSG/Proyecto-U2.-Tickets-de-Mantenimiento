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
    private readonly MaintenanceApiService _api;
    private readonly SessionService _session;
    private readonly ShellNavigationService _navigation;
    private readonly IUserInteractionService _interaction;
    private ReportDetailDto? _report;
    private string _commentText = string.Empty;
    private UrgencyOption? _selectedUrgency;
    private int _reportId;

    public ReportDetailViewModel(MaintenanceApiService api, SessionService session, ShellNavigationService navigation, IUserInteractionService interaction)
    {
        _api = api;
        _session = session;
        _navigation = navigation;
        _interaction = interaction;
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
        BackCommand = new RelayCommand(() => _navigation.Back?.Invoke());
    }

    public ReportDetailDto? Report { get => _report; private set => SetProperty(ref _report, value); }
    public ObservableCollection<UrgencyOption> Urgencies { get; }
    public string CommentText { get => _commentText; set => SetProperty(ref _commentText, value); }
    public UrgencyOption? SelectedUrgency { get => _selectedUrgency; set => SetProperty(ref _selectedUrgency, value); }
    public bool IsMaintenance => _session.CurrentAccount?.Role == nameof(TipoCuenta.Mantenimiento);
    public bool IsDepartment => _session.CurrentAccount?.Role == nameof(TipoCuenta.Departamento);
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
        _reportId = reportId;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (_reportId <= 0) return;
        IsBusy = true;
        ClearMessages();
        try
        {
            var loadedReport = await _api.GetReportDetailAsync(_reportId);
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
            await _api.AddCommentAsync(_reportId, new CreateComentarioDTO { Texto = CommentText.Trim() });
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
        try { await _api.ResolveReportAsync(_reportId); await LoadAsync(); SuccessMessage = "Reporte marcado como resuelto."; }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task CloseAsync()
    {
        if (!_interaction.Confirm("Confirmar cierre", "¿Confirmas que el trabajo quedó terminado y deseas cerrar definitivamente este reporte?"))
            return;

        IsBusy = true;
        ClearMessages();
        try { await _api.CloseReportAsync(_reportId); await LoadAsync(); SuccessMessage = "Cierre confirmado."; }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task ReopenAsync()
    {
        if (!_interaction.Confirm("Reabrir reporte", "¿El problema continúa y deseas reabrir este reporte?"))
            return;

        IsBusy = true;
        ClearMessages();
        try { await _api.ReopenReportAsync(_reportId); await LoadAsync(); SuccessMessage = "Reporte reabierto."; }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }

    private async Task ChangeUrgencyAsync()
    {
        if (SelectedUrgency is null) { ErrorMessage = "Selecciona una urgencia."; return; }
        IsBusy = true;
        ClearMessages();
        try { await _api.ChangeUrgencyAsync(_reportId, SelectedUrgency.Value); await LoadAsync(); SuccessMessage = "Urgencia actualizada."; }
        catch (Exception ex) { SetError(ex); }
        finally { IsBusy = false; }
    }
}
