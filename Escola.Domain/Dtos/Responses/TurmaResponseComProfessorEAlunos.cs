using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Dtos.Responses {
    public record TurmaResponseComProfessorEAlunos(
        Guid id,
        string Materia,
        ProfessorResponse professor,
        DateTime DataCadastro,
        List<AlunoResponse> alunos
        ) { };
}
