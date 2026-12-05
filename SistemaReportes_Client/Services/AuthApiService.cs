using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Http;
using SIstemaReportes_Core.DTOs;
using SistemaReportes_Client.Helpers;
using System.Net.Http;

namespace SistemaReportes_Client.Services;

public sealed class AuthApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly IHttpClientFactory _factory;
    private readonly SessionService _session;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    public AuthApiService(IHttpClientFactory factory, SessionService session)
    {
        _factory = factory;
        _session = session;
    }

    private HttpClient PublicClient => _factory.CreateClient("PublicApi");

    public async Task<LoginResponseDTO> LoginAsync(LoginDTO dto, CancellationToken cancellationToken = default)
    {
        using var response = await PublicClient.PostAsJsonAsync("api/auth", dto, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw await BuildApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<LoginResponseDTO>(JsonOptions, cancellationToken);
        return result ?? throw new ApiException(response.StatusCode, ["La API devolvió una respuesta de inicio de sesión vacía."]);
    }

    public async Task ChangePasswordAsync(CambiarPasswordDTO dto, CancellationToken cancellationToken = default)
    {
        using var response = await PublicClient.PostAsJsonAsync("api/auth/cambiar-password", dto, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw await BuildApiExceptionAsync(response, cancellationToken);
    }

    public async Task<bool> TryRestoreSessionAsync(CancellationToken cancellationToken = default)
    {
        var persistedRefreshToken = _session.LoadPersistedRefreshToken();
        if (string.IsNullOrWhiteSpace(persistedRefreshToken)) return false;

        try
        {
            var success = await RefreshCoreAsync(persistedRefreshToken, cancellationToken);
            if (!success) _session.ClearSession();
            return success;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (TaskCanceledException)
        {
            return false;
        }
    }

    public async Task<bool> TryRefreshAfterUnauthorizedAsync(string accessTokenUsed, CancellationToken cancellationToken)
    {
        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
            if (!string.IsNullOrWhiteSpace(_session.AccessToken) &&
                !string.Equals(_session.AccessToken, accessTokenUsed, StringComparison.Ordinal))
                return true;

            if (string.IsNullOrWhiteSpace(_session.RefreshToken)) return false;
            return await RefreshCoreAsync(_session.RefreshToken, cancellationToken);
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private async Task<bool> RefreshCoreAsync(string refreshToken, CancellationToken cancellationToken)
    {
        using var response = await PublicClient.PostAsJsonAsync(
            "api/auth/refresh", new RefreshTokenDTO { RefreshToken = refreshToken }, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.BadRequest)
            return false;

        if (!response.IsSuccessStatusCode)
            throw await BuildApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<LoginResponseDTO>(JsonOptions, cancellationToken);
        if (result is null || string.IsNullOrWhiteSpace(result.Jwt) || string.IsNullOrWhiteSpace(result.RefreshToken))
            return false;

        _session.SetTokens(result);
        return true;
    }

    private static async Task<ApiException> BuildApiExceptionAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var messages = new List<string>();
        var raw = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                using var document = JsonDocument.Parse(raw);
                if (document.RootElement.ValueKind == JsonValueKind.Array)
                {
                    messages.AddRange(document.RootElement.EnumerateArray()
                        .Where(x => x.ValueKind == JsonValueKind.String)
                        .Select(x => x.GetString() ?? string.Empty));
                }
                else if (document.RootElement.ValueKind == JsonValueKind.Object)
                {
                    if (document.RootElement.TryGetProperty("mensaje", out var message) && message.ValueKind == JsonValueKind.String)
                        messages.Add(message.GetString() ?? string.Empty);
                    else if (document.RootElement.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                        messages.Add(title.GetString() ?? string.Empty);
                }
                else if (document.RootElement.ValueKind == JsonValueKind.String)
                    messages.Add(document.RootElement.GetString() ?? string.Empty);
            }
            catch (JsonException)
            {
                messages.Add(raw);
            }
        }

        if (messages.Count == 0)
        {
            messages.Add(response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "Las credenciales o la sesión no son válidas.",
                HttpStatusCode.Forbidden => "La cuenta no tiene permisos para realizar esta operación.",
                HttpStatusCode.NotFound => "El recurso solicitado no existe.",
                _ => $"La API respondió {(int)response.StatusCode} ({response.ReasonPhrase})."
            });
        }
        return new ApiException(response.StatusCode, messages);
    }
}
