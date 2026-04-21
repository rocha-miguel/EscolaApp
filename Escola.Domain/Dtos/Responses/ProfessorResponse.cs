using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Dtos.Responses {
    public record ProfessorResponse(
        Guid id,
        DateTime datacadastro,
        string nome,
        string materia
        ) {}
}
