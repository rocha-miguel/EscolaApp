using Escola.Domain.Entities;
using Escola.Domain.Interfaces.Repositories;
using Escola.InfraData.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.InfraData.Repositories {
    public class TurmaRepository : ITurmaRepository {

        private readonly DataContext _dataContext;

        public TurmaRepository(DataContext dataContext) {
            _dataContext = dataContext;
        }

        public Turma Add(Turma turma) {

            _dataContext.Add(turma);
            _dataContext.SaveChanges();
            return turma;
        }

        public Turma Disabled(Guid TurmaId) {

            var turma = _dataContext.Set<Turma>().Where(t => t.Id == TurmaId).FirstOrDefault() ??
                throw new ApplicationException("Turma não encontrada.");

            turma.DataExclusao = DateTime.UtcNow.AddHours(-3);
            _dataContext.SaveChanges();
            return turma;
        }

        public ICollection<Turma> GetAll(int pageNumber, int pageSize) {
            return _dataContext.Set<Turma>()
                .Where(p => p.DataExclusao == null)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public Turma GetById(Guid TurmaId) {
            return _dataContext.Set<Turma>()
                 .Include(a => a.Alunos)
                 .Include(a => a.Professor)
                 .Where(a => a.Id == TurmaId && a.DataExclusao == null)
                 .FirstOrDefault() ?? throw new ApplicationException("Turma não enncontrado.");
        }
    }
}
