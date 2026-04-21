using Escola.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Interfaces.Services {
    public interface IAlunoService {

        Aluno Add(Aluno aluno);
        Aluno Disabled(Guid AlunoId);
        Aluno GetById(Guid AlunoId);
        ICollection<Aluno> GetAll(int pageNumber, int pageSize);
    }
}
