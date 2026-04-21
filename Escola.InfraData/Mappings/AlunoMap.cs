using Escola.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.InfraData.Mappings {
    public class AlunoMap : IEntityTypeConfiguration<Aluno> {
        public void Configure(EntityTypeBuilder<Aluno> builder) {
            builder.ToTable("Tb_Aluno");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id).HasColumnName("Id").IsRequired();
            builder.Property(a => a.DataCadastro).HasColumnName("Data_Cadastro").IsRequired();
            builder.Property(a => a.DataExclusao).HasColumnName("Data_Exclusao");

            builder.Property(a=> a.Nome).HasColumnName("Nome").HasMaxLength(100).IsRequired();
            builder.Property(a => a.Matricula).HasColumnName("Matricula").HasMaxLength(20).IsRequired();

            #region Mapeando Relacionamento Muitos para Muitos

            builder.HasMany(a => a.Turmas)
                .WithMany(t => t.Alunos);

            #endregion


        }
    }
}
