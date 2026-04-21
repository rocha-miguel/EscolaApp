using Escola.Domain.Dtos.Requests;
using Escola.Domain.Dtos.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Interfaces.Applications {
    public interface IAlunoApplication {

        AlunoResponse CadastrarAluno(AlunoRequest request);
        AlunoResponse DesativarAluno(Guid Id);
        AlunoResponseComTurmas ConsultarPorId(Guid Id);
        ICollection<AlunoResponse> ConsultarTodos(int pageNumber, int pageSize);
    }
}
