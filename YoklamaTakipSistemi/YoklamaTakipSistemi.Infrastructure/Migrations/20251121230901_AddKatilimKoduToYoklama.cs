using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YoklamaTakipSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddKatilimKoduToYoklama : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KatilimKodu",
                table: "Yoklamalar",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KatilimKodu",
                table: "Yoklamalar");
        }
    }
}
