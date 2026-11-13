using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositorio.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarSugestaoAvaliacaoIA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SugestoesAvaliacao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEntrevista = table.Column<int>(type: "int", nullable: false),
                    Parecer = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Modelo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TokensEntrada = table.Column<int>(type: "int", nullable: false),
                    TokensSaida = table.Column<int>(type: "int", nullable: false),
                    CriadaEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SugestoesAvaliacao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SugestoesAvaliacao_Entrevistas_IdEntrevista",
                        column: x => x.IdEntrevista,
                        principalTable: "Entrevistas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SugestoesCriterio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdSugestaoAvaliacao = table.Column<int>(type: "int", nullable: false),
                    IdCriterio = table.Column<int>(type: "int", nullable: false),
                    Nota = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    Justificativa = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Evidencia = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SugestoesCriterio", x => x.Id);
                    table.CheckConstraint("CK_SugestoesCriterio_Nota", "[Nota] BETWEEN 0 AND 10");
                    table.ForeignKey(
                        name: "FK_SugestoesCriterio_Criterios_IdCriterio",
                        column: x => x.IdCriterio,
                        principalTable: "Criterios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SugestoesCriterio_SugestoesAvaliacao_IdSugestaoAvaliacao",
                        column: x => x.IdSugestaoAvaliacao,
                        principalTable: "SugestoesAvaliacao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SugestoesAvaliacao_IdEntrevista_CriadaEm",
                table: "SugestoesAvaliacao",
                columns: new[] { "IdEntrevista", "CriadaEm" });

            migrationBuilder.CreateIndex(
                name: "IX_SugestoesCriterio_IdCriterio",
                table: "SugestoesCriterio",
                column: "IdCriterio");

            migrationBuilder.CreateIndex(
                name: "IX_SugestoesCriterio_IdSugestaoAvaliacao_IdCriterio",
                table: "SugestoesCriterio",
                columns: new[] { "IdSugestaoAvaliacao", "IdCriterio" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SugestoesCriterio");

            migrationBuilder.DropTable(
                name: "SugestoesAvaliacao");
        }
    }
}
