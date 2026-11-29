using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaReportes_API.Services;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;
using SIstemaReportes_Core.Validators;
using System.ComponentModel.DataAnnotations;

namespace SistemaReportes_API.Controllers
{
    [Route("api/tipos-problema")]
    [ApiController]
    [Authorize]
    public class TipoProblemaController : ControllerBase
    {
        private readonly TipoProblemaService service;
        private readonly CreateTipoProblemaValidator validatior;

        public TipoProblemaController(TipoProblemaService service, CreateTipoProblemaValidator validatior)
        {
            this.service = service;
            this.validatior = validatior;
        }

        [HttpPost]
        [Authorize(Roles = nameof(TipoCuenta.Planeacion))]
        public async Task<IActionResult> Create(CreateTipoProblemaDTO dto)
        {
            var response = validatior.Validate(dto);

            if (!response.IsValid)
                return BadRequest(response.Errors.Select(x => x.ErrorMessage));

            var tipo = await service.CreateAsync(dto);

            if (tipo is null)
                return BadRequest(new[] { "Ya existe un tipo de problema con ese nombre." });

            return Ok(new { tipo.Id, tipo.Nombre });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(TipoCuenta.Planeacion))]
        public async Task<IActionResult> Update(int id, CreateTipoProblemaDTO dto)
        {
            var resultado = validatior.Validate(dto);

            if (!resultado.IsValid)
                return BadRequest(resultado.Errors.Select(x => x.ErrorMessage));

            var (tipo, error) = await service.UpdateAsync(id, dto);

            if (tipo is null)
                return BadRequest(new[] { error });

            return Ok(new { tipo.Id, tipo.Nombre });
        }

        [HttpPut("{id:int}/activo/{activo}")]
        [Authorize(Roles = nameof(TipoCuenta.Planeacion))]
        public async Task<IActionResult> CambiarActivo(int id, bool activo)
        {
            var tipo = await service.CambiarActivoAsync(id, activo);

            if (tipo is null)
                return NotFound(new[] { "No se encontró el tipo de problema." });

            return Ok(new { tipo.Id, tipo.Nombre, Activo = tipo.Activo == 1 });
        }

        [HttpGet]
        [Authorize(Roles = nameof(TipoCuenta.Planeacion) + "," + nameof(TipoCuenta.Departamento))]
        public async Task<IActionResult> Listar()
        {
            var incluirInactivos = User.IsInRole(nameof(TipoCuenta.Planeacion));
            var tipos = await service.ListarAsync(incluirInactivos);

            return Ok(tipos.Select(tipo => new
            {
                tipo.Id,
                tipo.Nombre,
                Activo = tipo.Activo == 1
            }));
        }
    }
}
