using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DotnetMinimalApi.Migrations
{
    /// <inheritdoc />
    public partial class VehiclesMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Admins",
                table: "DOTNET_LAB_Admins");

            migrationBuilder.RenameTable(
                name: "DOTNET_LAB_Admins",
                newName: "DOTNET_LAB_Admins");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DOTNET_LAB_Admins",
                table: "DOTNET_LAB_Admins",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "DOTNET_LAB_Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Modelo = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Marca = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Ano = table.Column<int>(type: "int", maxLength: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DOTNET_LAB_Vehicles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DOTNET_LAB_Vehicles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DOTNET_LAB_Admins",
                table: "DOTNET_LAB_Admins");

            migrationBuilder.RenameTable(
                name: "DOTNET_LAB_Admins",
                newName: "DOTNET_LAB_Admins");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DOTNET_LAB_Admins",
                table: "DOTNET_LAB_Admins",
                column: "Id");
        }
    }
}
