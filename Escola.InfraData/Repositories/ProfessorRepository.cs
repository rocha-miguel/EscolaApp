using Escola.Domain.Entities;
using Escola.Domain.Interfaces.Repositories;
using Escola.InfraData.Contexts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Escola.InfraData.Repositories {
    public class ProfessorRepository : IProfessorRepository {

        private readonly DataContext _dataContext;

        public ProfessorRepository(DataContext dataContext) {
            _dataContext = dataContext;
        }

        public Professor Add(Professor professor) {
            _dataContext.Add(professor);
            _dataContext.SaveChanges();
            return professor;
        }

        public Professor Disabled(Guid ProfessorId) {
            var professor = _dataContext.Set<Professor>().Where(p=> p.Id == ProfessorId).FirstOrDefault() ?? 
                throw new ApplicationException("Professor não enncontrado.");

            professor.DataExclusao = DateTime.UtcNow.AddHours(-3);
            _dataContext.SaveChanges();
            return professor;
        }
        public Professor GetById(Guid ProfessorId) {
            return _dataContext.Set<Professor>().Where(p=> p.Id == ProfessorId && p.DataExclusao == null).FirstOrDefault() ??
                throw new ApplicationException("Professor não enncontrado.");
        }

        public ICollection<Professor> GetAll(int pageNumber, int pageSize) {
            return _dataContext.Set<Professor>()
                .Where(p => p.DataExclusao == null)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

    }
}
