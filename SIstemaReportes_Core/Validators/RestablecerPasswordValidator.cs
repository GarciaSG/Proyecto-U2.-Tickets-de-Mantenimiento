using FluentValidation;
using SIstemaReportes_Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.Validators
{
    public class RestablecerPasswordValidator : AbstractValidator<RestablecerPasswordDTO>
    {
        public RestablecerPasswordValidator()
        {
            RuleFor(x => x.PasswordTemporal)
                        .NotEmpty().WithMessage("Escribe la contraseña temporal.")
                        .Length(8, 64).WithMessage("La contraseña debe tener entre 8 y 64 caracteres.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirma la contraseña temporal.")
                .Equal(x => x.PasswordTemporal)
                .WithMessage("Las contraseñas no coinciden.");
        }
    }
}
