using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaReportes_API.Services;
using SIstemaReportes_Core.DTOs;
using SIstemaReportes_Core.Validators;

namespace SistemaReportes_API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService authService;
        private readonly LoginValidator validatior;
        private readonly CambiarPasswordValidator passwordValidator;

        public AuthController(AuthService authService, LoginValidator validatior, CambiarPasswordValidator passwordValidator)
        {
            this.authService = authService;
            this.validatior = validatior;
            this.passwordValidator = passwordValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var result = validatior.Validate(dto);

            if (!result.IsValid)
                return BadRequest(result.Errors.Select(x => x.ErrorMessage));

            var cuenta = await authService.ValidarCredencialesAsyc(dto);

            if (cuenta is null)
                return Unauthorized(new[] { "El usuario o contraseña son incorrectos" });

            if (cuenta.DebeCambiarPassword == 1)
            {
                return Ok(new LoginResponseDTO
                {
                    DebeCambiarPassword = cuenta.DebeCambiarPassword == 1
                });
            }

            return Ok(new LoginResponseDTO
            {
                DebeCambiarPassword = false,
                Jwt = authService.GenerarJwt(cuenta),
                RefreshToken = await authService.GenerarRefreshTokenAsync(cuenta.Id)
            });
        }

        [HttpPost("cambiar-password")]
        public async Task<IActionResult> CambiarPassword(CambiarPasswordDTO dto)
        {
            var response = passwordValidator.Validate(dto);

            if (!response.IsValid)
                return BadRequest(response.Errors.Select(x => x.ErrorMessage));

            if (!await authService.CambiarPasswordAsync(dto))
                return BadRequest(new[] { "No se pudo cambiar la contraseña temporal." });

            return Ok(new { mensaje = "Contraseña actualizada. Ya puedes iniciar sesión." });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Renovar(RefreshTokenDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
                return BadRequest(new[] { "Envía el refresh token." });

            var resultado = await authService.RenovarAsync(dto.RefreshToken);

            if (resultado is null)
                return Unauthorized(new[] { "La sesión venció o el token no es válido." });

            return Ok(resultado);
        }
    }
}
