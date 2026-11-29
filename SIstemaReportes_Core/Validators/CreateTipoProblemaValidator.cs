using FluentValidation;
using SIstemaReportes_Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.Validators
{
    public class CreateTipoProblemaValidator : AbstractValidator<CreateTipoProblemaDTO>
    {
        public CreateTipoProblemaValidator()
        {
            RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Escribe el nombre del tipo de problema.");
        }
    }
}
