using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FactService.InfrastructureLib.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPublishedState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "FactPages",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true); // Eksisterende indhold var allerede på skærmene, så det er udgivet

            migrationBuilder.AddColumn<string>(
                name: "Published",
                table: "FactPages",
                type: "longtext",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublished",
                table: "FactPages");

            migrationBuilder.DropColumn(
                name: "Published",
                table: "FactPages");
        }
    }
}
