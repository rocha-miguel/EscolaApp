using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Dtos.Responses {
    public record AlunoResponseComTurmas(
        Guid id,
        string Nome,
        string Matricula,
        DateTime DataCadastro,
        List<TurmaResponse> turmas
        ) { };
}
