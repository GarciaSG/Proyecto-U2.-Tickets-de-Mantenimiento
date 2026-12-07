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

    public Task<List<DepartmentDto>> GetDepartmentsAsync(CancellationToken m)
    {
         return GetAsync<List<DepartmentDto>>("api/departamentos", m);
    }

    public Task CreateDepartmentAsync(CreateDepartamentoDTO dto, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Post, "api/departamentos", dto, m);
    }

    public Task ResetDepartmentPasswordAsync(int id, RestablecerPasswordDTO dto, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Put, $"api/departamentos/{id}/password", dto, m);

    }

    public Task SetDepartmentActiveAsync(int id, bool active, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Put, $"api/departamentos/{id}/activo/{active.ToString().ToLowerInvariant()}", null, m);

    }

    public Task<List<CatalogItemDto>> GetProblemTypesAsync(CancellationToken m)
    {
        return GetAsync<List<CatalogItemDto>>("api/tipos-problema", m);

    }

    public Task CreateProblemTypeAsync(CreateTipoProblemaDTO dto, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Post, "api/tipos-problema", dto, m);

    }

    public Task UpdateProblemTypeAsync(int id, CreateTipoProblemaDTO dto, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Put, $"api/tipos-problema/{id}", dto, m);
    }

    public Task SetProblemTypeActiveAsync(int id, bool active, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Put, $"api/tipos-problema/{id}/activo/{active.ToString().ToLowerInvariant()}", null, m);

    }

    public Task<List<CatalogItemDto>> GetPlacesAsync(CancellationToken m)
    {
        return GetAsync<List<CatalogItemDto>>("api/lugares", m);

    }

    public Task CreatePlaceAsync(CreateLugarDTO dto, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Post, "api/lugares", dto, m);

    }

    public Task UpdatePlaceAsync(int id, CreateLugarDTO dto, CancellationToken m)
    {
       return SendNoContentAsync(HttpMethod.Put, $"api/lugares/{id}", dto, m);
    }

    public Task SetPlaceActiveAsync(int id, bool active, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Put, $"api/lugares/{id}/activo/{active.ToString().ToLowerInvariant()}", null, m);

    }

    public Task<CreatedReportDto> CreateReportAsync(CreateReporteDTO dto, CancellationToken m)
    {
        return SendAsync<CreatedReportDto>(HttpMethod.Post, "api/reportes", dto, m);
    }

    public Task<List<ReportListItemDto>> GetMyReportsAsync(EstadoReporte? state, CancellationToken m)
    {
        var path = "api/reportes/mis-reportes";
        if (state.HasValue) path += $"?estado={(int)state.Value}";
        return GetAsync<List<ReportListItemDto>>(path, m);
    }

    public Task<List<ReportListItemDto>> GetPendingReportsAsync(CancellationToken m)
    {
        return GetAsync<List<ReportListItemDto>>("api/reportes/pendientes", m);

    }

    public Task<List<ReportListItemDto>> GetAllReportsAsync(CancellationToken m)
    {
        return GetAsync<List<ReportListItemDto>>("api/reportes/todos", m);
    }

    public Task<ReportDetailDto> GetReportDetailAsync(int id, CancellationToken m = default)
    {
        return GetAsync<ReportDetailDto>($"api/reportes/{id}", m);

    }

    public Task ResolveReportAsync(int id, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Put, $"api/reportes/{id}/resolver", null, m);

    }

    public Task ReopenReportAsync(int id, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Put, $"api/reportes/{id}/reabrir", null, m);

    }

    public Task CloseReportAsync(int id, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Put, $"api/reportes/{id}/cerrar", null, m);

    }

    public Task ChangeUrgencyAsync(int id, Urgencia urgency, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Put, $"api/reportes/{id}/urgencia/{(int)urgency}", null, m);

    }

    public Task AddCommentAsync(int id, CreateComentarioDTO dto, CancellationToken m)
    {
        return SendNoContentAsync(HttpMethod.Post, $"api/reportes/{id}/comentarios", dto, m);

    }

    public Task<List<MonthlySummaryItemDto>> GetMonthlySummaryAsync(int year, int month, CancellationToken m)
    {
        return GetAsync<List<MonthlySummaryItemDto>>($"api/reportes/agregado-mensual?anio={year}&mes={month}", m);

    }

    private async Task<T> GetAsync<T>(string path, CancellationToken m)
    {
        var response = await client.GetAsync(path, m);
        await EnsureSuccessAsync(response, m);
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, m);
        return result ?? throw new ApiException(response.StatusCode, ["La API devolvió una respuesta vacía o inválida."]);
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string path, object? body, CancellationToken m)
    {
        var request = new HttpRequestMessage(method, path);
        if (body is not null) request.Content = JsonContent.Create(body);
        var response = await client.SendAsync(request, m);
        await EnsureSuccessAsync(response, m);
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, m);
        return result ?? throw new ApiException(response.StatusCode, ["La API devolvió una respuesta vacía o inválida."]);
    }

    private async Task SendNoContentAsync(HttpMethod method, string path, object? body, CancellationToken m)
    {
        var request = new HttpRequestMessage(method, path);
        if (body is not null) request.Content = JsonContent.Create(body);
        var response = await client.SendAsync(request, m);
        await EnsureSuccessAsync(response, m);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken m)
    {
        if (response.IsSuccessStatusCode) return;
        var messages = new List<string>();
        var raw = await response.Content.ReadAsStringAsync(m);
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                var doc = JsonDocument.Parse(raw);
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
