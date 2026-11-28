using FluentValidation;
using SIstemaReportes_Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.Validators
{
    public class CreateDepartamentoValidator : AbstractValidator<CreateDepartamentoDTO>
    {
        public CreateDepartamentoValidator()
        {
            RuleFor(x => x.Identificador)
            .NotEmpty().WithMessage("Escribe el nombre del departamento.")
            .MaximumLength(120).WithMessage("El identificador admite hasta 120 caracteres.");

            RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
                 .MinimumLength(8).MaximumLength(64).WithMessage("La contraseña debe tener entre 8 y 64 caracteres.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirma la contraseña.")
                .Equal(x => x.Password).WithMessage("Las contraseñas no coinciden.");
        }
    }
}
