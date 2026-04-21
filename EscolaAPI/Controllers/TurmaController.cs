using Escola.APP.Services;
using Escola.Domain.Dtos.Requests;
using Escola.Domain.Interfaces.Applications;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class TurmaController : ControllerBase {

        private readonly ITurmaApplication _turmaApplication;

        public TurmaController(ITurmaApplication turmaApplication) {
            _turmaApplication = turmaApplication;
        }

        [HttpPost("cadastrar-turma")]
        public IActionResult CadastrarTurma([FromBody] TurmaRequest request) {
            try {
                var turma = _turmaApplication.CadastrarTurma(request);
                return Ok(turma);
            } catch (ApplicationException e) {
                return BadRequest(e.Message);
            } catch (ValidationException e) {
                return BadRequest(e.Errors.Select
                    (ex => new { ex.PropertyName, ex.ErrorMessage }));
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("buscar-turma-por-id/{id}")]
        public IActionResult BuscarTurmaPorId(Guid id) {
            try {
                var turma = _turmaApplication.ConsultarPorId(id);
                return Ok(turma);
            } catch (ApplicationException e) {
                return NotFound(e.Message);
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("buscar-todas-turmas")]
        public IActionResult BuscarTodasTurmas(int pageNumber = 1, int pageSize = 10) {
            try {
                var turmas = _turmaApplication.ConsultarTodos(pageNumber, pageSize);
                return Ok(turmas);
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }

        [HttpDelete("desativar-turma/{id}")]
        public IActionResult DesativarTurma(Guid id) {
            try {
                var turma = _turmaApplication.DesativarTurma(id);
                return Ok(turma);
            } catch (ApplicationException e) {
                return NotFound(e.Message);
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }

    }
}
