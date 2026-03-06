using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeBrokerItau.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarTabelaComprasProgramadas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "compras_programadas",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cliente_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    cesta_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    valor_aporte = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    data_programada = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Status = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_execucao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    correlation_id = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    erro = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compras_programadas", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_compras_programadas_cliente_id",
                table: "compras_programadas",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_compras_programadas_data",
                table: "compras_programadas",
                column: "data_programada");

            migrationBuilder.CreateIndex(
                name: "ix_compras_programadas_status",
                table: "compras_programadas",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "ix_compras_programadas_execucao_status",
                table: "compras_programadas",
                columns: new[] { "data_execucao", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "compras_programadas");
        }
    }
}
