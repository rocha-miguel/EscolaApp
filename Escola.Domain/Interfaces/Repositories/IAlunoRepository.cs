using Escola.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Interfaces.Repositories {
    public interface IAlunoRepository {
        Aluno Add(Aluno aluno);
        Aluno Disabled(Guid AlunoId);
        Aluno GetById(Guid Alunoid);
        ICollection<Aluno> GetAll(int pageNumber, int pageSize);
    }
}
