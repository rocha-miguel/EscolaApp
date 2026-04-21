using Escola.Domain.Dtos.Requests;
using Escola.Domain.Dtos.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Interfaces.Applications {
    public interface ITurmaApplication {

        TurmaResponse CadastrarTurma(TurmaRequest request);
        TurmaResponse DesativarTurma(Guid Id);
        TurmaResponseComProfessorEAlunos ConsultarPorId(Guid Id);
        ICollection<TurmaResponse> ConsultarTodos(int pageNumber, int pageSize);
    }
}
