using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Dtos.Responses {
    public record AlunoResponse(
        Guid id,
        string Nome,
        string Matricula,
        DateTime DataCadastro
        
        ) { };
}
