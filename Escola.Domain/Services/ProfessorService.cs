using Escola.Domain.Entities;
using Escola.Domain.Interfaces.Repositories;
using Escola.Domain.Interfaces.Services;
using Escola.Domain.Vallidators;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Services {
    public class ProfessorService : IProfessorService {

        private readonly IProfessorRepository _professorRepository;

        public ProfessorService(IProfessorRepository professorRepository) {
            _professorRepository = professorRepository;
        }

        public Professor Add(Professor professor) {
            var validator = new ProfessorValidators();
            var result = validator.Validate(professor);

            if (!result.IsValid)
                throw new ValidationException(result.Errors);

            return _professorRepository.Add(professor);
        }

        public Professor Disabled(Guid ProfessorId) {
            return _professorRepository.Disabled(ProfessorId);
        }

        public ICollection<Professor> GetAll(int pageNumber, int pageSize) {
            return _professorRepository.GetAll(pageNumber, pageSize);
        }

        public Professor GetById(Guid ProfessorId) {
            return _professorRepository.GetById(ProfessorId);
        }
    }
}
