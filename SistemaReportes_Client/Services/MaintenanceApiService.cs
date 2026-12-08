using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;
using SistemaReportes_Client.Helpers;
using SistemaReportes_Client.Models;
using System.Net.Http;

namespace SistemaReportes_Client.Services;

public sealed class MaintenanceApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly HttpClient client;

    public MaintenanceApiService(HttpClient Client)
    {
        client = Client;
    }

    public Task<List<DepartmentDto>> GetDepartmentsAsync(CancellationToken ct = default)
        => GetAsync<List<DepartmentDto>>("api/departamentos", ct);

    public Task CreateDepartmentAsync(CreateDepartamentoDTO dto, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Post, "api/departamentos", dto, ct);

    public Task ResetDepartmentPasswordAsync(int id, RestablecerPasswordDTO dto, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/departamentos/{id}/password", dto, ct);

    public Task SetDepartmentActiveAsync(int id, bool active, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/departamentos/{id}/activo/{active.ToString().ToLowerInvariant()}", null, ct);

    public Task<List<CatalogItemDto>> GetProblemTypesAsync(CancellationToken ct = default)
        => GetAsync<List<CatalogItemDto>>("api/tipos-problema", ct);

    public Task CreateProblemTypeAsync(CreateTipoProblemaDTO dto, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Post, "api/tipos-problema", dto, ct);

    public Task UpdateProblemTypeAsync(int id, CreateTipoProblemaDTO dto, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/tipos-problema/{id}", dto, ct);

    public Task SetProblemTypeActiveAsync(int id, bool active, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/tipos-problema/{id}/activo/{active.ToString().ToLowerInvariant()}", null, ct);

    public Task<List<CatalogItemDto>> GetPlacesAsync(CancellationToken ct = default)
        => GetAsync<List<CatalogItemDto>>("api/lugares", ct);

    public Task CreatePlaceAsync(CreateLugarDTO dto, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Post, "api/lugares", dto, ct);

    public Task UpdatePlaceAsync(int id, CreateLugarDTO dto, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/lugares/{id}", dto, ct);

    public Task SetPlaceActiveAsync(int id, bool active, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/lugares/{id}/activo/{active.ToString().ToLowerInvariant()}", null, ct);

    public Task<CreatedReportDto> CreateReportAsync(CreateReporteDTO dto, CancellationToken ct = default)
        => SendAsync<CreatedReportDto>(HttpMethod.Post, "api/reportes", dto, ct);

    public Task<List<ReportListItemDto>> GetMyReportsAsync(EstadoReporte? state, CancellationToken ct = default)
    {
        var path = "api/reportes/mis-reportes";
        if (state.HasValue) path += $"?estado={(int)state.Value}";
        return GetAsync<List<ReportListItemDto>>(path, ct);
    }

    public Task<List<ReportListItemDto>> GetPendingReportsAsync(CancellationToken ct = default)
        => GetAsync<List<ReportListItemDto>>("api/reportes/pendientes", ct);

    public Task<List<ReportListItemDto>> GetAllReportsAsync(CancellationToken ct = default)
        => GetAsync<List<ReportListItemDto>>("api/reportes/todos", ct);

    public Task<ReportDetailDto> GetReportDetailAsync(int id, CancellationToken ct = default)
        => GetAsync<ReportDetailDto>($"api/reportes/{id}", ct);

    public Task ResolveReportAsync(int id, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/reportes/{id}/resolver", null, ct);

    public Task ReopenReportAsync(int id, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/reportes/{id}/reabrir", null, ct);

    public Task CloseReportAsync(int id, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/reportes/{id}/cerrar", null, ct);

    public Task ChangeUrgencyAsync(int id, Urgencia urgency, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Put, $"api/reportes/{id}/urgencia/{(int)urgency}", null, ct);

    public Task AddCommentAsync(int id, CreateComentarioDTO dto, CancellationToken ct = default)
        => SendNoContentAsync(HttpMethod.Post, $"api/reportes/{id}/comentarios", dto, ct);

    public Task<List<MonthlySummaryItemDto>> GetMonthlySummaryAsync(int year, int month, CancellationToken ct = default)
        => GetAsync<List<MonthlySummaryItemDto>>($"api/reportes/agregado-mensual?anio={year}&mes={month}", ct);

    private async Task<T> GetAsync<T>(string path, CancellationToken ct)
    {
        using var response = await client.GetAsync(path, ct);
        await EnsureSuccessAsync(response, ct);
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
        return result ?? throw new ApiException(response.StatusCode, ["La API devolvió una respuesta vacía o inválida."]);
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null) request.Content = JsonContent.Create(body);
        using var response = await client.SendAsync(request, ct);
        await EnsureSuccessAsync(response, ct);
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
        return result ?? throw new ApiException(response.StatusCode, ["La API devolvió una respuesta vacía o inválida."]);
    }

    private async Task SendNoContentAsync(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null) request.Content = JsonContent.Create(body);
        using var response = await client.SendAsync(request, ct);
        await EnsureSuccessAsync(response, ct);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode) return;
        var messages = new List<string>();
        var raw = await response.Content.ReadAsStringAsync(ct);
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                    messages.AddRange(doc.RootElement.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString() ?? string.Empty));
                else if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    foreach (var key in new[] { "mensaje", "message", "title" })
                        if (doc.RootElement.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String)
                        {
                            messages.Add(value.GetString() ?? string.Empty);
                            break;
                        }
                }
                else if (doc.RootElement.ValueKind == JsonValueKind.String)
                    messages.Add(doc.RootElement.GetString() ?? string.Empty);
            }
            catch (JsonException) { messages.Add(raw); }
        }

        if (messages.Count == 0)
            messages.Add(response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "La sesión no es válida o ha expirado.",
                HttpStatusCode.Forbidden => "Tu cuenta no tiene permisos para realizar esta acción.",
                HttpStatusCode.NotFound => "No se encontró el registro solicitado.",
                HttpStatusCode.BadRequest => "La API rechazó los datos enviados. Revisa los campos.",
                _ => $"Error de API: {(int)response.StatusCode} {response.ReasonPhrase}."
            });

        throw new ApiException(response.StatusCode, messages);
    }
}
