using Escola.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.InfraData.Mappings {
    public class TurmaMap : IEntityTypeConfiguration<Turma> {
        public void Configure(EntityTypeBuilder<Turma> builder) {
            builder.ToTable("Tb_Turma");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id).HasColumnName("Id").IsRequired();
            builder.Property(t => t.DataCadastro).HasColumnName("Data_Cadastro").IsRequired();
            builder.Property(t => t.DataExclusao).HasColumnName("Data_Exclusao");

            builder.Property(t=> t.Materia).HasColumnName("Materia").IsRequired().HasMaxLength(100);
            builder.Property(t=> t.ProfessorId).HasColumnName("Professor_Id").IsRequired();

            #region Relacionamentos

            builder.HasOne(t => t.Professor)
                .WithMany()
                .HasForeignKey(t => t.ProfessorId);

            #endregion
        }
    }
}
