using Escola.APP.Services;
using Escola.Domain.Dtos.Requests;
using Escola.Domain.Interfaces.Applications;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class AlunoController : ControllerBase {

        private readonly IAlunoApplication _alunoApplication;

        public AlunoController(IAlunoApplication alunoApplication) {
            _alunoApplication = alunoApplication;
        }

        [HttpPost("cadastrar-aluno")]
        public IActionResult CadastrarAluno([FromBody] AlunoRequest request) {

            try {
                var aluno = _alunoApplication.CadastrarAluno(request);
                return Ok(aluno);
            } catch (ApplicationException e) {
                return BadRequest(e.Message);
            } catch (ValidationException e) {
                return BadRequest(e.Errors.Select
                    (ex => new { ex.PropertyName, ex.ErrorMessage }));
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }

        }

        [HttpGet("buscar-aluno-por-id/{id}")]
        public IActionResult BuscarAlunoPorId(Guid id) {
            try {
                var aluno = _alunoApplication.ConsultarPorId(id);
                return Ok(aluno);
            } catch (ApplicationException e) {
                return NotFound(e.Message);
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("buscar-todos-alunos")]
        public IActionResult BuscarTodosAlunos(int pageNumber = 1, int pageSize = 10) {
            try {
                var alunos = _alunoApplication.ConsultarTodos(pageNumber, pageSize);
                return Ok(alunos);
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }

        [HttpDelete("desativar-aluno/{id}")]
        public IActionResult DesativarAluno(Guid id) {
            try {
                var aluno = _alunoApplication.DesativarAluno(id);
                return Ok(aluno);
            } catch (ApplicationException e) {
                return NotFound(e.Message);
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }
    }
}
