using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Entities {
    public class Aluno : BaseEntity {
        public string Nome { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public List<Turma>? Turmas { get; set; } = new List<Turma>();
    }
}
