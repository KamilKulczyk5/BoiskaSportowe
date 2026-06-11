using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoiskaSportowe.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGodzinaToRezerwacja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Rezerwacje",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Godzina",
                table: "Rezerwacje",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Godzina",
                table: "Rezerwacje");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Rezerwacje",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
