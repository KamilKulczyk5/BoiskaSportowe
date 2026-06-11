using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoiskaSportowe.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddZdjecieBoiska : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ZdjecieUrl",
                table: "Boiska",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ZdjecieUrl",
                table: "Boiska");
        }
    }
}
