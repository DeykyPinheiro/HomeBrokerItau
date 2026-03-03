using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeBrokerItau.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cestas_cestas",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descricao = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_ativacao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    data_inativacao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Status = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cestas_cestas", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "clientes_clientes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cpf = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ValorAporteMensal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiaVencimentoAporte = table.Column<int>(type: "int", nullable: false),
                    cesta_id = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_adesao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_cancelamento = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes_clientes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "compras_ordens",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    data_execucao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    valor_total_aporte = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    quantidade_clientes = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compras_ordens", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "custodia_master",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cliente_id = table.Column<long>(type: "bigint", nullable: false),
                    saldo_disponivel = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    data_ultima_atualizacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_custodia_master", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ir_dedo_duro",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    distribuicao_compra_id = table.Column<long>(type: "bigint", nullable: false),
                    cliente_id = table.Column<long>(type: "bigint", nullable: false),
                    valor_base = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    Aliquota = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false),
                    valor_ir = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    data_publicacao_kafka = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    status_publicacao = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ir_dedo_duro", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cestas_ativos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cesta_id = table.Column<long>(type: "bigint", nullable: false),
                    Ticker = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    percentual_alocacao = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cestas_ativos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cestas_ativos_cestas_cestas_cesta_id",
                        column: x => x.cesta_id,
                        principalTable: "cestas_cestas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "compras_distribuicoes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ordem_compra_id = table.Column<long>(type: "bigint", nullable: false),
                    cliente_id = table.Column<long>(type: "bigint", nullable: false),
                    Ticker = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Quantidade = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    preco_unitario = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    valor_total = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    ir_dedo_duro = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compras_distribuicoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_compras_distribuicoes_compras_ordens_ordem_compra_id",
                        column: x => x.ordem_compra_id,
                        principalTable: "compras_ordens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "custodia_filhotes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    custodia_master_id = table.Column<long>(type: "bigint", nullable: false),
                    Ticker = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Quantidade = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    preco_medio = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    data_ultima_compra = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_custodia_filhotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_custodia_filhotes_custodia_master_custodia_master_id",
                        column: x => x.custodia_master_id,
                        principalTable: "custodia_master",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_cestas_ativos_cesta_ticker",
                table: "cestas_ativos",
                columns: new[] { "cesta_id", "Ticker" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cestas_status",
                table: "cestas_cestas",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "ix_clientes_cpf",
                table: "clientes_clientes",
                column: "cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_clientes_status",
                table: "clientes_clientes",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "ix_compras_distribuicoes_ordem_cliente",
                table: "compras_distribuicoes",
                columns: new[] { "ordem_compra_id", "cliente_id" });

            migrationBuilder.CreateIndex(
                name: "ix_compras_distribuicoes_ticker",
                table: "compras_distribuicoes",
                column: "Ticker");

            migrationBuilder.CreateIndex(
                name: "ix_compras_ordens_data",
                table: "compras_ordens",
                column: "data_execucao");

            migrationBuilder.CreateIndex(
                name: "ix_compras_ordens_status",
                table: "compras_ordens",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "ix_custodia_filhotes_master_ticker",
                table: "custodia_filhotes",
                columns: new[] { "custodia_master_id", "Ticker" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_custodia_master_cliente",
                table: "custodia_master",
                column: "cliente_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ir_dedo_duro_distribuicao",
                table: "ir_dedo_duro",
                column: "distribuicao_compra_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ir_dedo_duro_status",
                table: "ir_dedo_duro",
                column: "status_publicacao");

            migrationBuilder.CreateIndex(
                name: "ix_ir_dedo_duro_status_created",
                table: "ir_dedo_duro",
                columns: new[] { "status_publicacao", "created_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cestas_ativos");

            migrationBuilder.DropTable(
                name: "clientes_clientes");

            migrationBuilder.DropTable(
                name: "compras_distribuicoes");

            migrationBuilder.DropTable(
                name: "custodia_filhotes");

            migrationBuilder.DropTable(
                name: "ir_dedo_duro");

            migrationBuilder.DropTable(
                name: "cestas_cestas");

            migrationBuilder.DropTable(
                name: "compras_ordens");

            migrationBuilder.DropTable(
                name: "custodia_master");
        }
    }
}
