using FluentValidation;
using SIstemaReportes_Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.Validators
{
    public class CambiarPasswordValidator : AbstractValidator<CambiarPasswordDTO>
    {
        public CambiarPasswordValidator()
        {
            RuleFor(x => x.User).NotEmpty().WithMessage("Escribe el identificador.");

            RuleFor(x => x.PasswordTemporal).NotEmpty().WithMessage("Escribe la contraseña temporal.");

            RuleFor(x => x.PasswordNueva)
                .NotEmpty().WithMessage("Escribe la contraseña nueva.")
                .Length(8, 64).WithMessage("La contraseña debe tener entre 8 y 64 caracteres.")
                .NotEqual(x => x.PasswordTemporal)
                .WithMessage("La contraseña nueva debe ser distinta de la temporal.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirma la contraseña nueva.")
                .Equal(x => x.PasswordNueva)
                .WithMessage("Las contraseñas no coinciden.");
        }
    }
}
