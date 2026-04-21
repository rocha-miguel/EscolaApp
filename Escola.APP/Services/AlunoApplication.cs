using Escola.Domain.Dtos.Requests;
using Escola.Domain.Dtos.Responses;
using Escola.Domain.Entities;
using Escola.Domain.Interfaces.Applications;
using Escola.Domain.Interfaces.Services;
using Escola.Domain.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.APP.Services {
    public class AlunoApplication : IAlunoApplication {

        private readonly IAlunoService _alunoService;

        public AlunoApplication(IAlunoService alunoService) {
            _alunoService = alunoService;
        }

        public AlunoResponse CadastrarAluno(AlunoRequest request) {
            var aluno = new Aluno {
                Nome = request.Nome,
                Matricula = request.Matricula
            };

            var alunoCadastrado = _alunoService.Add(aluno);

            return new AlunoResponse(
                id: alunoCadastrado.Id,
                Nome: request.Nome,
                Matricula: request.Matricula,
                DataCadastro: alunoCadastrado.DataCadastro
                );
        }

        public AlunoResponseComTurmas ConsultarPorId(Guid Id) {
            var aluno = _alunoService.GetById(Id);

            return new AlunoResponseComTurmas
                (
                    id: aluno.Id,
                    DataCadastro: aluno.DataCadastro,
                    Nome: aluno.Nome,
                    Matricula: aluno.Matricula,
                    turmas: aluno.Turmas != null ? aluno.Turmas.Select(turma => new TurmaResponse(
                        id: turma.Id,
                        Materia: turma.Materia,
                        ProfessorId: turma.ProfessorId,
                        DataCadastro: turma.DataCadastro
                    )).ToList() : new List<TurmaResponse>()
                );
        }

        public ICollection<AlunoResponse> ConsultarTodos(int pageNumber, int pageSize) {

            var alunos = _alunoService.GetAll(pageNumber, pageSize);

            return alunos.Select(aluno => new AlunoResponse(
                id: aluno.Id,
                Nome: aluno.Nome,
                Matricula: aluno.Matricula,
                DataCadastro: aluno.DataCadastro
                )).ToList();
        }

        public AlunoResponse DesativarAluno(Guid Id) {

            var alunoDesativado = _alunoService.Disabled(Id);

            return new AlunoResponse(
                id: alunoDesativado.Id,
                Nome: alunoDesativado.Nome,
                Matricula: alunoDesativado.Matricula,
                DataCadastro: alunoDesativado.DataCadastro
                );
        }
    }
}
