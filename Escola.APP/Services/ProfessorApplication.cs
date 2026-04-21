using Escola.Domain.Dtos.Requests;
using Escola.Domain.Dtos.Responses;
using Escola.Domain.Entities;
using Escola.Domain.Interfaces.Applications;
using Escola.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.APP.Services {
    public class ProfessorApplication : IProfessorApplication {

        private readonly IProfessorService _professorService;

        public ProfessorApplication(IProfessorService professorService) {
            _professorService = professorService;
        }

        public ProfessorResponse CadastrarProfessor(ProfessorRequest request) {
            var professor = new Professor {
                Nome = request.Nome,
                Materia = request.Materia
            };

            var professorCadastrado = _professorService.Add(professor);

            return new ProfessorResponse
                (
                    id : professorCadastrado.Id,
                    datacadastro : professorCadastrado.DataCadastro,
                    nome : professorCadastrado.Nome,
                    materia: professorCadastrado.Materia
                );

        }

        public ProfessorResponse ConsultarPorId(Guid Id) {
            var professor = _professorService.GetById(Id);

            return new ProfessorResponse
                (
                    id: professor.Id,
                    datacadastro: professor.DataCadastro,
                    nome: professor.Nome,
                    materia: professor.Materia
                );
        }

        public ICollection<ProfessorResponse> ConsultarTodos(int pageNumber, int pageSize) {
            var professores = _professorService.GetAll(pageNumber, pageSize);

            return professores.Select(professor => new ProfessorResponse
                (
                    id: professor.Id,
                    datacadastro: professor.DataCadastro,
                    nome: professor.Nome,
                    materia: professor.Materia
                )).ToList();
        }

        public ProfessorResponse DesativarProfessor(Guid Id) {
            var professorDesativado = _professorService.Disabled(Id);

            return new ProfessorResponse
                (
                    id: professorDesativado.Id,
                    datacadastro: professorDesativado.DataCadastro,
                    nome: professorDesativado.Nome,
                    materia: professorDesativado.Materia
                );

        }
    }
}
