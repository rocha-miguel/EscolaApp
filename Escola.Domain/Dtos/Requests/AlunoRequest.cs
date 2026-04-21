using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Dtos.Requests {
    public record AlunoRequest(
        string Nome,
        string Matricula
        ) { };
}
