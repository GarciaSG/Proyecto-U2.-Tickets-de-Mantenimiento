using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaReportes_API.Repositories;
using SistemaReportes_API.Services;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;
using SIstemaReportes_Core.Validators;

namespace SistemaReportes_API.Controllers
{
    [Route("api/departamentos")]
    [ApiController]
    [Authorize(Roles = nameof(TipoCuenta.Planeacion))]
    public class DepartamentoController : ControllerBase
    {
        private readonly DepartamentoService service;
        private readonly CreateDepartamentoValidator validator;
        private readonly RestablecerPasswordValidator restablecerValidator;

        public DepartamentoController(DepartamentoService service, CreateDepartamentoValidator validator, RestablecerPasswordValidator restablecerValidator)
        {
            this.service = service;
            this.validator = validator;
            this.restablecerValidator = restablecerValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Create (CreateDepartamentoDTO dto)
        {
            var response = validator.Validate(dto);
            if (!response.IsValid)
                return BadRequest(response.Errors.Select(x => x.ErrorMessage));

            var cuenta = await service.CreateAsync(dto);

            if (cuenta is null)
                return BadRequest(new[] { "El identificador ya existe" });

            return Ok(new
            {
                cuenta.Id,
                cuenta.Identificador
            });
        }

        [HttpPut("{id:int}/password")]
        public async Task<IActionResult> RestablecerPassword(int id, RestablecerPasswordDTO dto)
        {
            var response = restablecerValidator.Validate(dto);

            if (!response.IsValid)
                return BadRequest(response.Errors.Select(x => x.ErrorMessage));
            var actualizado = await service.RestabelcerPasswordAsync(id, dto);

            if (!actualizado)
                return NotFound(new[] { "no se encontro el departamento." });

            return Ok(new { mensaje = "Contraseña temporal actualizada." });
        }

        [HttpPut("{id:int}/activo/{activo}")]
        public async Task<IActionResult> CambiarActivo(int id, bool activo)
        {
            var resultado = await service.CambiarActivoAsync(id, activo);

            if (resultado.Cuenta is null)
                return BadRequest(new[] { resultado.Error });

            return Ok(new
            {
                resultado.Cuenta.Id,
                resultado.Cuenta.Identificador,
                Activo = resultado.Cuenta.Activo == 1
            });
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var departamentos = await service.ListarAsync();

            return Ok(departamentos.Select(cuenta => new
            {
                cuenta.Id,
                cuenta.Identificador,
                Activo = cuenta.Activo == 1
            }));
        }
    }
}
