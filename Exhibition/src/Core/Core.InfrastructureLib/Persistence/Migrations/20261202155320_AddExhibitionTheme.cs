using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.InfrastructureLib.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddExhibitionTheme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Theme",
                table: "Exhibitions",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "skov");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Theme",
                table: "Exhibitions");
        }
    }
}
