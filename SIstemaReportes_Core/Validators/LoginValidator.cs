using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using SIstemaReportes_Core.DTOs;

namespace SIstemaReportes_Core.Validators
{
    public class LoginValidator : AbstractValidator<LoginDTO>
    {
        public LoginValidator()
        {
            RuleFor(x => x.User).NotEmpty().WithMessage("Escriba el nombre de usuario");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Escriba la contraseña");
        }
    }
}
