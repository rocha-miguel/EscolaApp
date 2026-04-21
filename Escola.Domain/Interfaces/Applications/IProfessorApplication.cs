using Escola.Domain.Dtos.Requests;
using Escola.Domain.Dtos.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Interfaces.Applications {
    public interface IProfessorApplication {
        ProfessorResponse CadastrarProfessor(ProfessorRequest request);
        ProfessorResponse DesativarProfessor(Guid Id);
        ProfessorResponse ConsultarPorId(Guid Id);
        ICollection<ProfessorResponse> ConsultarTodos(int pageNumber, int pageSize);
    }
}
