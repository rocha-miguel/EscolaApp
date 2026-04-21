using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Entities {
    public class Professor : BaseEntity {
        public string Nome { get; set; } = string.Empty;
        public string Materia { get; set; } = string.Empty;
    }
}