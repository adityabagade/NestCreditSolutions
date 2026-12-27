using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NestCreditSolutions.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddContactLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "ContactMessages",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "ContactMessages",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Area",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "City",
                table: "ContactMessages");
        }
    }
}
