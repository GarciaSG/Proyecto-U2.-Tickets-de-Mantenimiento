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

        public AuthController(AuthService authService, LoginValidator validatior)
        {
            this.authService = authService;
            this.validatior = validatior;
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
                Jwt = authService.GenerarJwt(cuenta)
            });
        }   
    }
}
