using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaReportes_API.Services;
using SIstemaReportes_Core.Common.Enumms;
using SIstemaReportes_Core.DTOs;
using SIstemaReportes_Core.Validators;
using System.Security.Claims;

namespace SistemaReportes_API.Controllers
{
    [Route("api/reportes")]
    [ApiController]
    public class ReporteController : ControllerBase
    {
        private readonly ReporteService service;
        private readonly CreateReporteValidator validator;
        private readonly CreateComentarioValidator comentarioValidator;

        public ReporteController( ReporteService service, CreateReporteValidator validator, CreateComentarioValidator comentarioValidator)
        {
            this.service = service;
            this.validator = validator;
            this.comentarioValidator = comentarioValidator;
        }

        [HttpPost]
        [Authorize(Roles = nameof(TipoCuenta.Departamento))]
        public async Task<IActionResult> Create(CreateReporteDTO dto)
        {
            var response = validator.Validate(dto);

            if (!response.IsValid)
                return BadRequest(response.Errors.Select(x => x.ErrorMessage));

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idCuenta))
                return Unauthorized();

            var resultado = await service.CreateAsync(idCuenta, dto);
            var reporte = resultado.Reporte;
            var error = resultado.Error;

            if (reporte is null)
                return BadRequest(new[] { error });

            return Ok(new 
            {
                reporte.Id,
                reporte.Estado,
                reporte.FechaCreacion 
            });
        }

        [HttpGet("pendientes")]
        [Authorize(Roles = nameof(TipoCuenta.Mantenimiento))]
        public async Task<IActionResult> ListarPendientes()
        {
            var reportes = await service.ListarPendientesAsync();

            return Ok(reportes.Select(reporte => new
            {
                reporte.Id,
                reporte.Descripcion,
                reporte.Estado,
                reporte.Urgencia,
                reporte.FechaCreacion,
                Departamento = reporte.IdCuentaNavigation.Identificador,
                Lugar = reporte.IdLugarNavigation.Nombre,
                TipoProblema = reporte.IdTipoProblemaNavigation.Nombre
            }));
        }

        [HttpPut("{id:int}/resolver")]
        [Authorize(Roles = nameof(TipoCuenta.Mantenimiento))]
        public async Task<IActionResult> Resolver(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idAutor))
                return Unauthorized();

            if (!await service.ResolverAsync(id, idAutor))
                return BadRequest(new[] { "El reporte no existe o no se puede resolver." });

            return Ok(new { mensaje = "Reporte resuelto." });
        }

        [HttpPut("{id:int}/reabrir")]
        [Authorize(Roles = nameof(TipoCuenta.Departamento))]
        public async Task<IActionResult> Reabrir(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idCuenta))
                return Unauthorized();

            if (!await service.ReabrirAsync(id, idCuenta))
                return BadRequest(new[] { "No se pudo reabrir el reporte." });

            return Ok(new { mensaje = "Reporte reabierto." });
        }

        [HttpPut("{id:int}/cerrar")]
        [Authorize(Roles = nameof(TipoCuenta.Departamento))]
        public async Task<IActionResult> Cerrar(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idCuenta))
                return Unauthorized();

            if (!await service.CerrarAsync(id, idCuenta))
                return BadRequest(new[] { "No se pudo cerrar el reporte." });

            return Ok(new { mensaje = "Reporte cerrado." });
        }

        [HttpGet("mis-reportes")]
        [Authorize(Roles = nameof(TipoCuenta.Departamento))]
        public async Task<IActionResult> MisReportes(EstadoReporte? estado)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idCuenta))
                return Unauthorized();

            var reportes = await service.ListarPorCuentaAsync(idCuenta, estado);

            return Ok(reportes.Select(reporte => new
            {
                reporte.Id,
                reporte.Descripcion,
                reporte.Estado,
                reporte.Urgencia,
                reporte.FechaCreacion,
                Lugar = reporte.IdLugarNavigation.Nombre,
                TipoProblema = reporte.IdTipoProblemaNavigation.Nombre
            }));
        }

        [HttpGet("agregado-mensual")]
        [Authorize(Roles = nameof(TipoCuenta.Planeacion))]
        public async Task<IActionResult> AgregadoMensual(int anio, int mes)
        {
            if (anio < 1 || anio > 9999 || mes < 1 || mes > 12)
                return BadRequest(new[] { "Indica un año y un mes válidos." });

            var resultado = await service.ListarAgregadoMensualAsync(anio, mes);
            return Ok(resultado);
        }

        [HttpPut("{id:int}/urgencia/{urgencia}")]
        [Authorize(Roles = nameof(TipoCuenta.Mantenimiento))]
        public async Task<IActionResult> CambiarUrgencia(int id, Urgencia urgencia)
        {
            if (!Enum.IsDefined(urgencia))
                return BadRequest(new[] { "Selecciona una urgencia válida." });

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idAutor))
                return Unauthorized();

            if (!await service.CambiarUrgenciaAsync(id, urgencia, idAutor))
                return NotFound(new[] { "No se encontró el reporte." });

            return Ok(new { mensaje = "Urgencia actualizada." });
        }

        [HttpPost("{id:int}/comentarios")]
        [Authorize(Roles = nameof(TipoCuenta.Mantenimiento) + "," + nameof(TipoCuenta.Departamento))]
        public async Task<IActionResult> AgregarComentario(int id, CreateComentarioDTO dto)
        {
            var resultado = comentarioValidator.Validate(dto);

            if (!resultado.IsValid)
                return BadRequest(resultado.Errors.Select(x => x.ErrorMessage));

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idAutor))
                return Unauthorized();

            var comentario = await service.AgregarComentarioAsync(id, idAutor, dto);

            if (comentario is null)
                return BadRequest(new[] { "No se pudo agregar el comentario a este reporte." });

            return Ok(new { comentario.Id, comentario.Texto, comentario.FechaComentario });
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = nameof(TipoCuenta.Mantenimiento) + "," + nameof(TipoCuenta.Departamento))]
        public async Task<IActionResult> ObtenerDetalle(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idCuenta))
                return Unauthorized();

            var reporte = await service.ObtenerDetalleAsync(id, idCuenta);

            if (reporte is null)
                return NotFound(new[] { "No se encontró el reporte." });

            return Ok(new
            {
                reporte.Id,
                reporte.Descripcion,
                reporte.Estado,
                reporte.Urgencia,
                reporte.FechaCreacion,
                Departamento = reporte.IdCuentaNavigation.Identificador,
                Lugar = reporte.IdLugarNavigation.Nombre,
                TipoProblema = reporte.IdTipoProblemaNavigation.Nombre,
                Comentarios = reporte.Comentario
                    .OrderBy(c => c.FechaComentario)
                    .ThenBy(c => c.Id)
                    .Select(c => new
                    {
                        c.Id,
                        c.Texto,
                        c.FechaComentario,
                        Autor = c.IdCuentaAutorNavigation.Identificador
                    }),
                Historial = reporte.Historialreporte
                    .OrderBy(h => h.FechaEvento)
                    .ThenBy(h => h.Id)
                    .Select(h => new
                    {
                        h.Id,
                        TipoEvento = ((TipoEvento)h.TipoEvento).ToString(),
                        h.FechaEvento,
                        h.ValorAnterior,
                        h.ValorNuevo,
                        Autor = h.IdCuentaAutorNavigation.Identificador
                    })
            });
        }
    }
}
