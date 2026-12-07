using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace SistemaReportes_Client.Services;
public sealed class JwtRefreshHandler : DelegatingHandler
{
    private readonly SessionService _session;
    private readonly AuthApiService _auth;

    public JwtRefreshHandler(SessionService session, AuthApiService auth)
    {
        _session = session;
        _auth = auth;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var tokenUsed = _session.AccessToken;
        var role = _session.CurrentAccount?.Role ?? "sin-sesion";
        if (!string.IsNullOrWhiteSpace(tokenUsed))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenUsed);

        System.Diagnostics.Debug.WriteLine(
            $"[WPF API] {request.Method} {request.RequestUri?.AbsolutePath} | Rol={role} | Bearer={(request.Headers.Authorization is not null)}");

        var isAuthEndpoint = request.RequestUri?.AbsolutePath.StartsWith("/api/auth", StringComparison.OrdinalIgnoreCase) == true;
        var retryRequest = await CloneRequestAsync(request, cancellationToken);

        HttpResponseMessage firstResponse;
        try
        {
            firstResponse = await base.SendAsync(request, cancellationToken);
        }
        catch
        {
            retryRequest.Dispose();
            throw;
        }

        System.Diagnostics.Debug.WriteLine(
            $"[WPF API] Respuesta inicial {(int)firstResponse.StatusCode} para {request.RequestUri?.AbsolutePath}.");

        if (firstResponse.StatusCode != HttpStatusCode.Unauthorized ||
            isAuthEndpoint ||
            string.IsNullOrWhiteSpace(tokenUsed))
        {
            retryRequest.Dispose();
            return firstResponse;
        }

        if (string.IsNullOrWhiteSpace(_session.RefreshToken))
        {
            retryRequest.Dispose();
            firstResponse.Dispose();
            _session.InvalidateSession();
            return CreateUnauthorizedResponse(request);
        }

        firstResponse.Dispose();

        bool refreshed;
        try
        {
            refreshed = await _auth.TryRefreshAfterUnauthorizedAsync(tokenUsed, cancellationToken);
        }
        catch
        {
            retryRequest.Dispose();
            throw;
        }

        if (!refreshed || string.IsNullOrWhiteSpace(_session.AccessToken))
        {
            retryRequest.Dispose();
            _session.InvalidateSession();
            return CreateUnauthorizedResponse(request);
        }

        retryRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.AccessToken);

        HttpResponseMessage retryResponse;
        try
        {
            retryResponse = await base.SendAsync(retryRequest, cancellationToken);
        }
        catch
        {
            retryRequest.Dispose();
            throw;
        }

        System.Diagnostics.Debug.WriteLine(
            $"[WPF API] Reintento {(int)retryResponse.StatusCode} para {retryRequest.RequestUri?.AbsolutePath}; Bearer={(retryRequest.Headers.Authorization is not null)}.");

        if (retryResponse.StatusCode == HttpStatusCode.Unauthorized)
        {
            _session.InvalidateSession();
        }

        return retryResponse;
    }

    private static HttpResponseMessage CreateUnauthorizedResponse(HttpRequestMessage request)
        => new(HttpStatusCode.Unauthorized)
        {
            RequestMessage = request,
            Content = new StringContent(
                "La sesión venció o fue revocada. Inicia sesión nuevamente.",
                Encoding.UTF8,
                "text/plain")
        };

    private static async Task<HttpRequestMessage> CloneRequestAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version,
            VersionPolicy = request.VersionPolicy
        };

        foreach (var header in request.Headers)
        {
            if (!header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        if (request.Content is not null)
        {
            var contentBytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
            clone.Content = new ByteArrayContent(contentBytes);
            foreach (var header in request.Content.Headers)
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        return clone;
    }
}
