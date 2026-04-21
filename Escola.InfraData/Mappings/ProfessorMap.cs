using Escola.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.InfraData.Mappings {
    public class ProfessorMap : IEntityTypeConfiguration<Professor> {
        public void Configure(EntityTypeBuilder<Professor> builder) {
            builder.ToTable("Tb_Professor");
            builder.HasKey(x => x.Id);

            builder.Property(p => p.Id).HasColumnName("Id").IsRequired();
            builder.Property(p=> p.DataCadastro).HasColumnName("Data_Cadastro").IsRequired();
            builder.Property(p=> p.DataExclusao).HasColumnName("Data_Exclusao").IsRequired(false);

            builder.Property(p => p.Nome).HasColumnName("Nome").HasMaxLength(100).IsRequired();
            builder.Property(p => p.Materia).HasColumnName("Materia").HasMaxLength(100).IsRequired();
        }
    }
}
