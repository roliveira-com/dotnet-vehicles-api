using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DotnetMinimalApi.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DOTNET_LAB_Admins",
                table: "DOTNET_LAB_Admins");

            migrationBuilder.RenameTable(
                name: "DOTNET_LAB_Admins",
                newName: "DOTNET_LAB_Admins");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Admins",
                table: "DOTNET_LAB_Admins",
                column: "Id");

            migrationBuilder.InsertData(
                table: "DOTNET_LAB_Admins",
                columns: new[] { "Id", "Email", "Perfil", "Senha" },
                values: new object[] { 1, "admin@admin.com.br", "Admin", "123456" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Admins",
                table: "DOTNET_LAB_Admins");

            migrationBuilder.DeleteData(
                table: "DOTNET_LAB_Admins",
                keyColumn: "Id",
                keyValue: 1);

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
