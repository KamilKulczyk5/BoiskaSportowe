using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoiskaSportowe.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailUzytkownik : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmailUzytkownika",
                table: "Rezerwacje",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailUzytkownika",
                table: "Rezerwacje");
        }
    }
}
