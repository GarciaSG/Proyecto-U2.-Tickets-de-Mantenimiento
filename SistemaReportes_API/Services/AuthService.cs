using Microsoft.IdentityModel.Tokens;
using SistemaReportes_API.Data;
using SistemaReportes_API.Models;
using SistemaReportes_API.Repositories;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;
using SIstemaReportes_Core.Validators;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SistemaReportes_API.Services
{
    public class AuthService
    {
        private readonly CuentaRepository cuentaRepository;
        private readonly LoginValidator validatior;
        private readonly IConfiguration configuration;

        public AuthService(CuentaRepository cuentaRepository, LoginValidator validatior, IConfiguration configuration)
        {
            this.cuentaRepository = cuentaRepository;
            this.validatior = validatior;
            this.configuration = configuration;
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
    }
}
