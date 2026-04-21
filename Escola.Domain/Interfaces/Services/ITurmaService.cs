using Escola.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Interfaces.Services {
    public interface ITurmaService {
        Turma Add(Turma turma);
        Turma Disabled(Guid TurmaId);
        Turma GetById(Guid TurmaId);
        ICollection<Turma> GetAll(int pageNumber, int pageSize);

    }
}
