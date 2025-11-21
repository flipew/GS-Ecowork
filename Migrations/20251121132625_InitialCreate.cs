using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GS.EcoWork.Migrations
{
   
    public partial class InitialCreate : Migration
    {
      
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_GS_ESTACAO_TRABALHO",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Codigo = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    TemComputador = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Disponivel = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_GS_ESTACAO_TRABALHO", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TB_GS_RESERVA",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NomeColaborador = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    DataReserva = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    EstacaoTrabalhoId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_GS_RESERVA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TB_GS_RESERVA_TB_GS_ESTACAO_TRABALHO_EstacaoTrabalhoId",
                        column: x => x.EstacaoTrabalhoId,
                        principalTable: "TB_GS_ESTACAO_TRABALHO",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TB_GS_RESERVA_EstacaoTrabalhoId",
                table: "TB_GS_RESERVA",
                column: "EstacaoTrabalhoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_GS_RESERVA");

            migrationBuilder.DropTable(
                name: "TB_GS_ESTACAO_TRABALHO");
        }
    }
}
