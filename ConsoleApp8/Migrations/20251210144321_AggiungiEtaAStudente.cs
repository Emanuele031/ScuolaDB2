using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp8.Migrations
{
    /// <inheritdoc />
    public partial class AggiungiEtaAStudente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Eta",
                table: "Studenti",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Eta",
                table: "Studenti");
        }
    }
}
