using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YoklamaTakipSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MakeOgretmenIdNullableInDers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "OgretmenId",
                table: "Dersler",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "OgretmenId",
                table: "Dersler",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
