using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using SIstemaReportes_Core.DTOs;
using SIstemaReportes_Core.Common.Enumms;
using SistemaReportes_Client.Models;
using System.IO;

namespace SistemaReportes_Client.Services;

public sealed class SessionService
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("SistemaReportesMantenimiento-WPF-v1");
    private readonly string _refreshTokenPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SistemaReportesMantenimiento.WpfApi", "refresh-token.dat");

    public string? AccessToken { get; private set; }
    public string? RefreshToken { get; private set; }
    public SignedInAccount? CurrentAccount { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken) && CurrentAccount is not null;

    public event EventHandler? SessionExpired;

    public void SetTokens(LoginResponseDTO response)
    {
        if (string.IsNullOrWhiteSpace(response.Jwt) || string.IsNullOrWhiteSpace(response.RefreshToken))
            throw new InvalidOperationException("La API no entregó los tokens necesarios para iniciar sesión.");

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Jwt);
        var name = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name || c.Type == "name" || c.Type == "unique_name")?.Value
            ?? jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "sub")?.Value
            ?? string.Empty;
        var role = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role" || c.Type.EndsWith("/role", StringComparison.OrdinalIgnoreCase))?.Value
            ?? string.Empty;
        var idText = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "nameid" || c.Type == "sub")?.Value;
        _ = int.TryParse(idText, out var id);

        if (string.IsNullOrWhiteSpace(role))
            throw new InvalidOperationException("El JWT no contiene el rol de la cuenta.");
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("El JWT no contiene el identificador de la cuenta.");

        PersistRefreshToken(response.RefreshToken);
        AccessToken = response.Jwt;
        RefreshToken = response.RefreshToken;
        CurrentAccount = new SignedInAccount { Id = id, Name = name, Role = role };
    }

    public string? LoadPersistedRefreshToken()
    {
        try
        {
            if (!File.Exists(_refreshTokenPath)) return null;
            var protectedBytes = File.ReadAllBytes(_refreshTokenPath);
            var clearBytes = ProtectedData.Unprotect(protectedBytes, Entropy, DataProtectionScope.CurrentUser);
            RefreshToken = Encoding.UTF8.GetString(clearBytes);
            return RefreshToken;
        }
        catch
        {
            ClearSession();
            return null;
        }
    }

    public void InvalidateSession()
    {
        ClearSession();
        SessionExpired?.Invoke(this, EventArgs.Empty);
    }

    public void ClearSession()
    {
        AccessToken = null;
        RefreshToken = null;
        CurrentAccount = null;
        try
        {
            if (File.Exists(_refreshTokenPath)) File.Delete(_refreshTokenPath);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private void PersistRefreshToken(string token)
    {
        var directory = Path.GetDirectoryName(_refreshTokenPath)!;
        Directory.CreateDirectory(directory);
        var clearBytes = Encoding.UTF8.GetBytes(token);
        var protectedBytes = ProtectedData.Protect(clearBytes, Entropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(_refreshTokenPath, protectedBytes);
    }
}
