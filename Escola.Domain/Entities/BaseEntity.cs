using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Domain.Entities {
    public class BaseEntity {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime DataCadastro { get; set; } = DateTime.UtcNow.AddHours(-3); //descontando fusohorario
        public DateTime? DataExclusao { get; set; }
    }
}
