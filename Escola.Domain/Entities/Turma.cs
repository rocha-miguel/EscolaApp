using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Entities {
    public class Turma : BaseEntity {
        public string Materia { get; set; } = string.Empty;
        public Guid ProfessorId { get; set; }



        #region Relacionamentos
        public Professor? Professor { get; set; }
        public List<Aluno>? Alunos { get; set; } = new List<Aluno>();
        #endregion
    }
}
