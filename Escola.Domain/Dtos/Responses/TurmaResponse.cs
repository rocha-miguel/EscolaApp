using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Dtos.Responses {
    public record TurmaResponse(
        Guid id,
        string Materia,
        Guid ProfessorId,
        DateTime DataCadastro
        ) { };
}
