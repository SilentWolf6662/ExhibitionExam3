using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuizService.InfrastructureLib.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPublishedState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "Quizzes",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true); // Eksisterende indhold var allerede på skærmene, så det er udgivet

            migrationBuilder.AddColumn<string>(
                name: "Published",
                table: "Quizzes",
                type: "longtext",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublished",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "Published",
                table: "Quizzes");
        }
    }
}
