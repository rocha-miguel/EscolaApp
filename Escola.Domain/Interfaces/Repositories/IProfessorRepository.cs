using Escola.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Interfaces.Repositories {
    public interface IProfessorRepository {
        Professor Add(Professor professor);
        Professor Disabled(Guid ProfessorId);
        Professor GetById(Guid ProfessorId);
        ICollection<Professor> GetAll(int pageNumber, int pageSize);
    }
}
