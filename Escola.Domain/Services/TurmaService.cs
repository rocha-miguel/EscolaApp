using Escola.Domain.Entities;
using Escola.Domain.Interfaces.Repositories;
using Escola.Domain.Interfaces.Services;
using Escola.Domain.Vallidators;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Services {
    public class TurmaService : ITurmaService {

        private readonly ITurmaRepository _turmaRepository;

        public TurmaService(ITurmaRepository turmaRepository) {
            _turmaRepository = turmaRepository;
        }

        public Turma Add(Turma turma) {
            var validator = new TurmaValidators();

            var result = validator.Validate(turma);

            if (!result.IsValid)
                throw new ValidationException(result.Errors);

            return _turmaRepository.Add(turma);
        }

        public Turma Disabled(Guid TurmaId) {

            return _turmaRepository.Disabled(TurmaId);
        }

        public ICollection<Turma> GetAll(int pageNumber, int pageSize) {

            return _turmaRepository.GetAll(pageNumber, pageSize);
        }

        public Turma GetById(Guid TurmaId) {

            return _turmaRepository.GetById(TurmaId);
        }
    }
}
