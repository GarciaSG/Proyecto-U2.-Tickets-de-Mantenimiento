using Microsoft.IdentityModel.Tokens;
using SistemaReportes_API.Data;
using SistemaReportes_API.Models;
using SistemaReportes_API.Repositories;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;
using SIstemaReportes_Core.Validators;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SistemaReportes_API.Services
{
    public class AuthService
    {
        private readonly CuentaRepository cuentaRepository;
        private readonly LoginValidator validatior;
        private readonly IConfiguration configuration;
        private readonly RefreshTokenRepository refreshTokenRepository;

        public AuthService(CuentaRepository cuentaRepository, LoginValidator validatior, IConfiguration configuration, RefreshTokenRepository refreshTokenRepository)
        {
            this.cuentaRepository = cuentaRepository;
            this.validatior = validatior;
            this.configuration = configuration;
            this.refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<Cuenta?> ValidarCredencialesAsyc(LoginDTO dto)
        {
            if (!validatior.Validate(dto).IsValid)
                return null;

            var cuenta = await cuentaRepository.BuscarPorIdentificadorAsync(dto.User.Trim());

            if (cuenta is null || cuenta.Activo != 1) 
                return null;

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, cuenta.PasswordHash)) 
                return null;

            return cuenta;
        }

        public string GenerarJwt(Cuenta cuenta)
        {
            var jwt = configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwt["SecretKey"]!);


            //generar credenciales
            var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            //generar claims

            var claims = new[] {
                new Claim(ClaimTypes.NameIdentifier, cuenta.Id.ToString()),
                new Claim(ClaimTypes.Name, cuenta.Identificador),
                new Claim(ClaimTypes.Role, ((TipoCuenta)cuenta.TipoCuenta).ToString())
            };
            //GENERAR EL TOKEN DEL USUARIO

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<bool> CambiarPasswordAsync(CambiarPasswordDTO dto)
        {
            var cuenta = await ValidarCredencialesAsyc(new LoginDTO
            {
                User = dto.User,
                Password = dto.PasswordTemporal
            });

            if (cuenta is null || cuenta.DebeCambiarPassword != 1)
                return false;

            var hashNuevo = BCrypt.Net.BCrypt.HashPassword(dto.PasswordNueva);

            return await cuentaRepository.CambiarPasswordTemporalAsync(
                cuenta.Id, cuenta.PasswordHash, hashNuevo);
        }

        public async Task<string> GenerarRefreshTokenAsync(int idCuenta)
        {
            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            var ahora = DateTime.UtcNow;

            await refreshTokenRepository.AddAsync(new Refreshtoken
            {
                IdCuenta = idCuenta,
                TokenHash = CalcularHashRefreshToken(token),
                FechaCreacion = ahora,
                FechaExpiracion = ahora.AddDays(7),
                Revocado = 0
            });

            return token;
        }

        private static string CalcularHashRefreshToken(string token)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(hash.AsSpan(0, 18));
        }

        public async Task<LoginResponseDTO?> RenovarAsync(string refreshToken)
        {
            var hash = CalcularHashRefreshToken(refreshToken);
            var token = refreshTokenRepository.GetByToken(hash);

            if (token is null || token.Revocado != 0 || token.FechaExpiracion <= DateTime.UtcNow)
                return null;

            var cuenta = await cuentaRepository.GetByIdAsync(token.IdCuenta);

            if (cuenta is null || cuenta.Activo != 1 ||cuenta.DebeCambiarPassword != 0)
                return null;

            return new LoginResponseDTO
            {
                DebeCambiarPassword = false,
                Jwt = GenerarJwt(cuenta),
                RefreshToken = refreshToken
            };
        }
    }
}
