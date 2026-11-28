using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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

        public DepartamentoController(DepartamentoService service, CreateDepartamentoValidator validator)
        {
            this.service = service;
            this.validator = validator;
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
    }
}
