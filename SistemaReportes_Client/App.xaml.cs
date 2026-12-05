using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SistemaReportes_Client.Services;
using SistemaReportes_Client.ViewModels;

namespace SistemaReportes_Client;

public partial class App : Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.SetBasePath(AppContext.BaseDirectory);
                    configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    var baseUrl = context.Configuration["Api:BaseUrl"];
                    if (string.IsNullOrWhiteSpace(baseUrl))
                        throw new InvalidOperationException("Configura Api:BaseUrl en appsettings.json.");

                    var apiUri = new Uri(baseUrl, UriKind.Absolute);
                    services.AddSingleton<SessionService>();
                    services.AddSingleton<ShellNavigationService>();
                    services.AddSingleton<IUserInteractionService, WpfUserInteractionService>();
                    services.AddHttpClient("PublicApi", client =>
                    {
                        client.BaseAddress = apiUri;
                        client.Timeout = TimeSpan.FromSeconds(30);
                    });
                    services.AddSingleton<AuthApiService>();
                    services.AddTransient<JwtRefreshHandler>();
                    services.AddHttpClient<MaintenanceApiService>(client =>
                    {
                        client.BaseAddress = apiUri;
                        client.Timeout = TimeSpan.FromSeconds(30);
                    }).AddHttpMessageHandler<JwtRefreshHandler>();

                    services.AddTransient<LoginViewModel>();
                    services.AddTransient<ChangePasswordViewModel>();
                    services.AddTransient<ShellViewModel>();
                    services.AddTransient<NewReportViewModel>();
                    services.AddTransient<MyReportsViewModel>();
                    services.AddTransient<PendingReportsViewModel>();
                    services.AddTransient<ReportDetailViewModel>();
                    services.AddTransient<DepartmentsViewModel>();
                    services.AddTransient<CatalogManagementViewModel>();
                    services.AddTransient<MonthlySummaryViewModel>();
                    services.AddSingleton<MainWindowViewModel>();
                    services.AddSingleton<MainWindow>();
                })
                .Build();

            await _host.StartAsync();
            var window = _host.Services.GetRequiredService<MainWindow>();
            MainWindow = window;
            window.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "No se pudo iniciar el cliente. Verifica appsettings.json y los paquetes NuGet.\n\n" + ex.Message,
                "Sistema de reportes de mantenimiento",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            await _host.StopAsync(TimeSpan.FromSeconds(3));
            _host.Dispose();
        }
        base.OnExit(e);
    }
}
