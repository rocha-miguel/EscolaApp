using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Escola.InfraData.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tb_Aluno",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Matricula = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Data_Cadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Data_Exclusao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tb_Aluno", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tb_Professor",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Materia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Data_Cadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Data_Exclusao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tb_Professor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tb_Turma",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Materia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Professor_Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Data_Cadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Data_Exclusao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tb_Turma", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tb_Turma_Tb_Professor_Professor_Id",
                        column: x => x.Professor_Id,
                        principalTable: "Tb_Professor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlunoTurma",
                columns: table => new
                {
                    AlunosId = table.Column<Guid>(type: "uuid", nullable: false),
                    TurmasId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlunoTurma", x => new { x.AlunosId, x.TurmasId });
                    table.ForeignKey(
                        name: "FK_AlunoTurma_Tb_Aluno_AlunosId",
                        column: x => x.AlunosId,
                        principalTable: "Tb_Aluno",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlunoTurma_Tb_Turma_TurmasId",
                        column: x => x.TurmasId,
                        principalTable: "Tb_Turma",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlunoTurma_TurmasId",
                table: "AlunoTurma",
                column: "TurmasId");

            migrationBuilder.CreateIndex(
                name: "IX_Tb_Turma_Professor_Id",
                table: "Tb_Turma",
                column: "Professor_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlunoTurma");

            migrationBuilder.DropTable(
                name: "Tb_Aluno");

            migrationBuilder.DropTable(
                name: "Tb_Turma");

            migrationBuilder.DropTable(
                name: "Tb_Professor");
        }
    }
}
