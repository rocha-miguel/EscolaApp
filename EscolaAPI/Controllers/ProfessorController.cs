using Escola.Domain.Dtos.Requests;
using Escola.Domain.Interfaces.Applications;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessorController : ControllerBase {
        private readonly IProfessorApplication _professorApplication;

        public ProfessorController(IProfessorApplication professorApplication) {
            _professorApplication = professorApplication;
        }

        [HttpPost("cadastrar-professor")]
        public IActionResult CadastrarProfessor([FromBody] ProfessorRequest request) {
            try {
                var professor = _professorApplication.CadastrarProfessor(request);
                return Ok(professor);
            } catch (ApplicationException e) {
                return BadRequest(e.Message);
            } catch (ValidationException e) {
                return BadRequest(e.Errors.Select
                    (ex => new { ex.PropertyName, ex.ErrorMessage }));
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("buscar-professor-por-id/{id}")]
        public IActionResult BuscarProfessorPorId(Guid id) {
            try {
                var professor = _professorApplication.ConsultarPorId(id);
                return Ok(professor);
            } catch (ApplicationException e) {
                return NotFound(e.Message);
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("buscar-todos-professores")]
        public IActionResult BuscarTodosProfessores(int pageNumber = 1, int pageSize = 10) {
            try {
                var professores = _professorApplication.ConsultarTodos(pageNumber, pageSize);
                return Ok(professores);
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }
        }

        [HttpDelete("desativar-professor/{id}")]
        public IActionResult DesativarProfessor(Guid id) {
            try {
                var professor = _professorApplication.DesativarProfessor(id);
                return Ok(professor);
            } catch (ApplicationException e) {
                return NotFound(e.Message);
            } catch (Exception e) {
                return StatusCode(500, e.Message);
            }

        }
    }
}
