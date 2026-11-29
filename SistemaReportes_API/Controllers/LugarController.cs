using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaReportes_API.Services;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;
using SIstemaReportes_Core.Validators;

namespace SistemaReportes_API.Controllers
{
    [Route("api/lugares")]
    [ApiController]
    [Authorize]
    public class LugarController : ControllerBase
    {
        private readonly LugarService service;
        private readonly CreateLugarValidator validator;

        public LugarController(LugarService service, CreateLugarValidator validator)
        {
            this.service = service;
            this.validator = validator;
        }

        [HttpPost]
        [Authorize(Roles = nameof(TipoCuenta.Planeacion))]
        public async Task<IActionResult> Create(CreateLugarDTO dto)
        {
            var resultado = validator.Validate(dto);

            if (!resultado.IsValid)
                return BadRequest(resultado.Errors.Select(x => x.ErrorMessage));

            var lugar = await service.CreateAsync(dto);

            if (lugar is null)
                return BadRequest(new[] { "Ya existe un lugar con ese nombre." });

            return Ok(new { lugar.Id, lugar.Nombre });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(TipoCuenta.Planeacion))]
        public async Task<IActionResult> Update(int id, CreateLugarDTO dto)
        {
            var validacion = validator.Validate(dto);

            if (!validacion.IsValid)
                return BadRequest(validacion.Errors.Select(x => x.ErrorMessage));

            var (lugar, error) = await service.UpdateAsync(id, dto);

            if (lugar is null)
                return BadRequest(new[] { error });

            return Ok(new { lugar.Id, lugar.Nombre });
        }

        [HttpPut("{id:int}/activo/{activo}")]
        [Authorize(Roles = nameof(TipoCuenta.Planeacion))]
        public async Task<IActionResult> CambiarActivo(int id, bool activo)
        {
            var lugar = await service.CambiarActivoAsync(id, activo);

            if (lugar is null)
                return NotFound(new[] { "No se encontró el lugar." });

            return Ok(new
            {
                lugar.Id,
                lugar.Nombre,
                Activo = lugar.Activo == 1
            });
        }

        [HttpGet]
        [Authorize(Roles = nameof(TipoCuenta.Planeacion) + "," + nameof(TipoCuenta.Departamento))]
        public async Task<IActionResult> Listar()
        {
            var incluirInactivos = User.IsInRole(nameof(TipoCuenta.Planeacion));
            var lugares = await service.ListarAsync(incluirInactivos);

            return Ok(lugares.Select(lugar => new
            {
                lugar.Id,
                lugar.Nombre,
                Activo = lugar.Activo == 1
            }));
        }
    }
}
