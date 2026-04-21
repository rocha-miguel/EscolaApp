using Escola.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Vallidators {
    public class AlunoValidators : AbstractValidator<Aluno> {

        public AlunoValidators() {

            RuleFor(a => a.Nome)
                .NotEmpty().WithMessage("O nome do aluno é obrigatório.")
                .Length(6, 100).WithMessage("O nome do aluno deve ter de 6 a 100 caracteres.");

            RuleFor(p => p.Matricula)
                .NotEmpty().WithMessage("A matrícula do aluno é obrigatória.")
                .Length(3, 20).WithMessage("A matrícula do aluno deve ter de 3 a 20 caracteres.");
        }
    }
}
