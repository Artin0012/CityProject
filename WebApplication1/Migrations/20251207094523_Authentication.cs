using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class Authentication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PointsOfInterests_Cities_CityId",
                table: "PointsOfInterests");

            migrationBuilder.RenameColumn(
                name: "CityId",
                table: "PointsOfInterests",
                newName: "cityId");

            migrationBuilder.RenameIndex(
                name: "IX_PointsOfInterests_CityId",
                table: "PointsOfInterests",
                newName: "IX_PointsOfInterests_cityId");

            migrationBuilder.CreateTable(
                name: "Authentication",
                columns: table => new
                {
                    UserName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authentication", x => x.UserName);
                });

            migrationBuilder.InsertData(
                table: "Authentication",
                columns: new[] { "UserName", "Password" },
                values: new object[] { "artin", "0933751" });

            migrationBuilder.AddForeignKey(
                name: "FK_PointsOfInterests_Cities_cityId",
                table: "PointsOfInterests",
                column: "cityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PointsOfInterests_Cities_cityId",
                table: "PointsOfInterests");

            migrationBuilder.DropTable(
                name: "Authentication");

            migrationBuilder.RenameColumn(
                name: "cityId",
                table: "PointsOfInterests",
                newName: "CityId");

            migrationBuilder.RenameIndex(
                name: "IX_PointsOfInterests_cityId",
                table: "PointsOfInterests",
                newName: "IX_PointsOfInterests_CityId");

            migrationBuilder.AddForeignKey(
                name: "FK_PointsOfInterests_Cities_CityId",
                table: "PointsOfInterests",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
