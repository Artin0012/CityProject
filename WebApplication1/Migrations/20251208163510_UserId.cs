using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class UserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Authentication",
                table: "Authentication");

            migrationBuilder.DeleteData(
                table: "Authentication",
                keyColumn: "UserName",
                keyValue: "artin");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Authentication",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Authentication",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Authentication",
                table: "Authentication",
                column: "Id");

            migrationBuilder.InsertData(
                table: "Authentication",
                columns: new[] { "Id", "Email", "Password", "PhoneNumber", "UserName" },
                values: new object[] { 1, "Artinzare@gmail.com", "0933751", "09365243276", "artin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Authentication",
                table: "Authentication");

            migrationBuilder.DeleteData(
                table: "Authentication",
                keyColumn: "Id",
                keyColumnType: "int",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Authentication");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Authentication",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Authentication",
                table: "Authentication",
                column: "UserName");

            migrationBuilder.InsertData(
                table: "Authentication",
                columns: new[] { "UserName", "Email", "Password", "PhoneNumber" },
                values: new object[] { "artin", "Artinzare@gmail.com", "0933751", "09365243276" });
        }
    }
}
