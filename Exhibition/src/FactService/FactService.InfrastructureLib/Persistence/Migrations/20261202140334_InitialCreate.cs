using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FactService.InfrastructureLib.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FactPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactPages", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FactPageExhibitions",
                columns: table => new
                {
                    ExhibitionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    FactPageId = table.Column<Guid>(type: "char(36)", nullable: false),
                    ButtonSlot = table.Column<int>(type: "int", nullable: true),
                    ButtonText = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactPageExhibitions", x => new { x.FactPageId, x.ExhibitionId });
                    table.ForeignKey(
                        name: "FK_FactPageExhibitions_FactPages_FactPageId",
                        column: x => x.FactPageId,
                        principalTable: "FactPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Facts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    FactPageId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "longtext", nullable: true),
                    Content = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Facts_FactPages_FactPageId",
                        column: x => x.FactPageId,
                        principalTable: "FactPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MediaBoxes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    FactPageId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Context = table.Column<string>(type: "longtext", nullable: true),
                    MediaUrl = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediaBoxes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MediaBoxes_FactPages_FactPageId",
                        column: x => x.FactPageId,
                        principalTable: "FactPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_FactPageExhibitions_ExhibitionId",
                table: "FactPageExhibitions",
                column: "ExhibitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Facts_FactPageId",
                table: "Facts",
                column: "FactPageId");

            migrationBuilder.CreateIndex(
                name: "IX_MediaBoxes_FactPageId",
                table: "MediaBoxes",
                column: "FactPageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FactPageExhibitions");

            migrationBuilder.DropTable(
                name: "Facts");

            migrationBuilder.DropTable(
                name: "MediaBoxes");

            migrationBuilder.DropTable(
                name: "FactPages");
        }
    }
}
