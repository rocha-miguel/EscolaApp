using Escola.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Interfaces.Services {
    public interface IProfessorService {
        Professor Add(Professor professor);
        Professor Disabled(Guid ProfessorId);
        Professor GetById(Guid ProfessorId);
        ICollection<Professor> GetAll(int pageNumber, int pageSize);
    }
}
