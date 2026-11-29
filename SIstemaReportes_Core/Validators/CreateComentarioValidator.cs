using FluentValidation;
using SIstemaReportes_Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIstemaReportes_Core.Validators
{
    public class CreateComentarioValidator : AbstractValidator<CreateComentarioDTO>
    {
        public CreateComentarioValidator()
        {
            RuleFor(x => x.Texto)
           .NotEmpty().WithMessage("Escribe un comentario.")
           .Must(texto => texto.Trim().Length <= 500)
           .WithMessage("El comentario admite hasta 500 caracteres.");
        }
    }
}
