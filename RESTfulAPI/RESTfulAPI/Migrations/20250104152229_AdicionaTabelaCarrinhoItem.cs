using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RESTfulAPI.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaTabelaCarrinhoItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produtos_ModoEntrega_ModoEntregaId",
                table: "Produtos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ModoEntrega",
                table: "ModoEntrega");

            migrationBuilder.RenameTable(
                name: "ModoEntrega",
                newName: "ModosEntrega");

            migrationBuilder.AlterColumn<decimal>(
                name: "EmStock",
                table: "Produtos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ModosEntrega",
                table: "ModosEntrega",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "CarrinhoItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProdutoId = table.Column<int>(type: "int", nullable: false),
                    NomeProduto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    PrecoUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstoqueDisponivel = table.Column<int>(type: "int", nullable: false),
                    ImagemProduto = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    DataAdicionado = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarrinhoItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CarrinhoItems_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarrinhoItems_ProdutoId",
                table: "CarrinhoItems",
                column: "ProdutoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produtos_ModosEntrega_ModoEntregaId",
                table: "Produtos",
                column: "ModoEntregaId",
                principalTable: "ModosEntrega",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produtos_ModosEntrega_ModoEntregaId",
                table: "Produtos");

            migrationBuilder.DropTable(
                name: "CarrinhoItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ModosEntrega",
                table: "ModosEntrega");

            migrationBuilder.RenameTable(
                name: "ModosEntrega",
                newName: "ModoEntrega");

            migrationBuilder.AlterColumn<int>(
                name: "EmStock",
                table: "Produtos",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ModoEntrega",
                table: "ModoEntrega",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Produtos_ModoEntrega_ModoEntregaId",
                table: "Produtos",
                column: "ModoEntregaId",
                principalTable: "ModoEntrega",
                principalColumn: "Id");
        }
    }
}
