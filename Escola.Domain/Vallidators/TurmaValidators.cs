using Escola.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Vallidators {
    public class TurmaValidators : AbstractValidator<Turma> {

        public TurmaValidators() {

            RuleFor(t => t.Materia)
                .NotEmpty().WithMessage("A matéria da turma é obrigatória.")
                .Length(6, 100).WithMessage("A matéria da turma deve ter de 6 a 100 caracteres.");
            RuleFor(t => t.ProfessorId)
               .NotEmpty().WithMessage("O ID do professor é obrigatório.");

        }
    }
}
