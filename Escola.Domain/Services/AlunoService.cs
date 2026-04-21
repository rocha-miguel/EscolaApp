using Escola.Domain.Entities;
using Escola.Domain.Interfaces.Repositories;
using Escola.Domain.Interfaces.Services;
using Escola.Domain.Vallidators;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Services {
    public class AlunoService : IAlunoService {

        private readonly IAlunoRepository _alunoRepository;

        public AlunoService(IAlunoRepository alunoRepository) {
            _alunoRepository = alunoRepository;
        }

        public Aluno Add(Aluno aluno) {
            var validator = new AlunoValidators();
            var result = validator.Validate(aluno);

            if (!result.IsValid)
                throw new ValidationException(result.Errors);

            return _alunoRepository.Add(aluno);

        }

        public Aluno Disabled(Guid AlunoId) {

            return _alunoRepository.Disabled(AlunoId);
        }

        public ICollection<Aluno> GetAll(int pageNumber, int pageSize) {
            
            return _alunoRepository.GetAll(pageNumber, pageSize);
        }

        public Aluno GetById(Guid AlunoId) {
            
            return _alunoRepository.GetById(AlunoId);
        }
    }
}
