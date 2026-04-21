using Escola.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Interfaces.Repositories {
    public interface ITurmaRepository {

        Turma Add(Turma turma);
        Turma Disabled(Guid TurmaId);
        Turma GetById(Guid TurmaId);
        ICollection<Turma> GetAll(int pageNumber, int pageSize);
    }
}
