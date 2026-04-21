using Escola.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Vallidators {
    public class ProfessorValidators : AbstractValidator<Professor> {
        public ProfessorValidators() {

            RuleFor(p=> p.Nome)
                .NotEmpty().WithMessage("O nome do professor é obrigatório.")
                .Length(6,100).WithMessage("O nome do professor deve ter de 6 a 100 caracteres.");
            
            RuleFor(p=> p.Materia)
                .NotEmpty().WithMessage("A matéria do professor é obrigatória.")
                .Length(6, 50).WithMessage("A matéria do professor deve ter de 3 a 50 caracteres.");

        }
    }
}
