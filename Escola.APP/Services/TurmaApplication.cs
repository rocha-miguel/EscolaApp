using Escola.Domain.Dtos.Requests;
using Escola.Domain.Dtos.Responses;
using Escola.Domain.Entities;
using Escola.Domain.Interfaces.Applications;
using Escola.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.APP.Services {
    public class TurmaApplication : ITurmaApplication {

        private readonly ITurmaService _turmaService;

        public TurmaApplication(ITurmaService turmaService) {
            _turmaService = turmaService;
        }

        public TurmaResponse CadastrarTurma(TurmaRequest request) {

            var turma = new Turma {
                Materia = request.Materia,
                ProfessorId = request.ProfessorId
            };

            var turmaCadastrada = _turmaService.Add(turma);

            return new TurmaResponse(
                id: turmaCadastrada.Id,
                Materia: turmaCadastrada.Materia,
                ProfessorId: turmaCadastrada.ProfessorId,
                DataCadastro: turmaCadastrada.DataCadastro
                );
        }

        public TurmaResponseComProfessorEAlunos ConsultarPorId(Guid Id) {
            var turma = _turmaService.GetById(Id);

            return new TurmaResponseComProfessorEAlunos(
                id: turma.Id,
                Materia: turma.Materia,
                professor: new ProfessorResponse(
                    id: turma.Professor.Id,
                    nome: turma.Professor.Nome,
                    datacadastro: turma.Professor.DataCadastro,
                    materia: turma.Professor.Materia
                ),
                DataCadastro: turma.DataCadastro,
                alunos: turma.Alunos.Select(a => new AlunoResponse(
                    id: a.Id,
                    Nome: a.Nome,
                    DataCadastro: a.DataCadastro,
                    Matricula: a.Matricula
                )).ToList()
            );
        }

        public ICollection<TurmaResponse> ConsultarTodos(int pageNumber, int pageSize) {

            var turmas = _turmaService.GetAll(pageNumber, pageSize);

            return turmas.Select(t => new TurmaResponse(
                id: t.Id,
                Materia: t.Materia,
                ProfessorId: t.ProfessorId,
                DataCadastro: t.DataCadastro
            )).ToList();
        }

        public TurmaResponse DesativarTurma(Guid Id) {
            var turmaDesativada = _turmaService.Disabled(Id);

            return new TurmaResponse(
                id: turmaDesativada.Id,
                Materia: turmaDesativada.Materia,
                ProfessorId: turmaDesativada.ProfessorId,
                DataCadastro: turmaDesativada.DataCadastro
            );


        }
    }
}
