using FluentValidation;
using SIstemaReportes_Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.Validators
{
    public class CreateReporteValidator : AbstractValidator<CreateReporteDTO>
    {
        public CreateReporteValidator()
        {
            RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("Escribe la descripción del problema.")
            .Must(descripcion => descripcion.Trim().Length is >= 10 and <= 500)
            .WithMessage("La descripción debe tener entre 10 y 500 caracteres.");

            RuleFor(x => x.IdTipoProblema)
                .GreaterThan(0).WithMessage("Selecciona un tipo de problema.");

            RuleFor(x => x.IdLugar)
                .GreaterThan(0).WithMessage("Selecciona un lugar.");

            RuleFor(x => x.Urgencia)
                .IsInEnum().WithMessage("Selecciona una urgencia válida.");
        }
    }
}
