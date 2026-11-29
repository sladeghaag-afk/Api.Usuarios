using Api.Usuarios.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Api.Usuarios.Domain.Validators
{
    public class UsuarioValidator : AbstractValidator <Usuario>
    {
        public UsuarioValidator()
        {
            RuleFor(u => u.Nome)
                .NotEmpty().WithMessage("Informe o nome do usuário.")
                .MinimumLength(6).WithMessage("Informe no mínimo 6 caracteres.")
                .MaximumLength(150).WithMessage("Informe no máximo 150 caracteres.");
            RuleFor(u => u.Email)
                .NotEmpty().WithMessage("Informe o e-mail do usuário.")
                .EmailAddress().WithMessage("Informe um endereço de e-mail válido.");

            //Validações para a senha do usuário        PAREI AQUI

            RuleFor(u => u.Senha)
                .NotEmpty().WithMessage("Informe a senha do usuário.")
                .Matches("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[^\\w\\s])\\S{8,}$")
                .WithMessage("A senha deve conter pelo menos uma letra minúscula, uma letra maiúscula, um número, um caractere especial e no mínimo 8 caracteres.");
               

        }

    }
}
