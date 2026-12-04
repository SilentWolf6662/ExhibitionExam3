using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FactService.InfrastructureLib.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPageContentsAndSubpages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentFactPageId",
                table: "FactPages",
                type: "char(36)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PageContents",
                columns: table => new
                {
                    Key = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Json = table.Column<string>(type: "longtext", nullable: true),
                    DraftJson = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PageContents", x => x.Key);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_FactPages_ParentFactPageId",
                table: "FactPages",
                column: "ParentFactPageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PageContents");

            migrationBuilder.DropIndex(
                name: "IX_FactPages_ParentFactPageId",
                table: "FactPages");

            migrationBuilder.DropColumn(
                name: "ParentFactPageId",
                table: "FactPages");
        }
    }
}
