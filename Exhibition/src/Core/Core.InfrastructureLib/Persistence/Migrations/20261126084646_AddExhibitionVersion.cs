using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.InfrastructureLib.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddExhibitionVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "Exhibitions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Version",
                table: "Exhibitions");
        }
    }
}
