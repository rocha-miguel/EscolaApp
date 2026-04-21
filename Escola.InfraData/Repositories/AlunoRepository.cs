using Escola.Domain.Entities;
using Escola.Domain.Interfaces.Repositories;
using Escola.InfraData.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.InfraData.Repositories {
    public class AlunoRepository : IAlunoRepository {

        private readonly DataContext _dataContext;

        public AlunoRepository(DataContext dataContext) {
            _dataContext = dataContext;
        }

        public Aluno Add(Aluno aluno) {
            _dataContext.Add(aluno);
            _dataContext.SaveChanges();
            return aluno;
        }

        public Aluno Disabled(Guid AlunoId) {
            var aluno = _dataContext.Set<Aluno>().Where(a => a.Id == AlunoId).FirstOrDefault() ??
                 throw new ApplicationException("Aluno não enncontrado.");

            aluno.DataExclusao = DateTime.UtcNow.AddHours(-3);
            _dataContext.SaveChanges();
            return aluno;
        }

        public ICollection<Aluno> GetAll(int pageNumber, int pageSize) {
            return _dataContext.Set<Aluno>()
                .Where(p => p.DataExclusao == null)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public Aluno GetById(Guid Alunoid) {
            return _dataContext.Set<Aluno>()
                .Include(a => a.Turmas)
                .Where(a => a.Id == Alunoid && a.DataExclusao == null)
                .FirstOrDefault() ?? throw new ApplicationException("Aluno não enncontrado.");
        }
    }
}
