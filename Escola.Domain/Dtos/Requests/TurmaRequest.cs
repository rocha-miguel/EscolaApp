using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Dtos.Requests {
    public record TurmaRequest(
        string Materia,
        Guid ProfessorId
        ) { };
}
