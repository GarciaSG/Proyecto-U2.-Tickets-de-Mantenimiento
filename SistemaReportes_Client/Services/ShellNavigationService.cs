namespace SistemaReportes_Client.Services;

public sealed class ShellNavigationService
{
    public Action<int>? OpenReport { get; set; }
    public Action? GoToMyReports { get; set; }
    public Action? Back { get; set; }
}
