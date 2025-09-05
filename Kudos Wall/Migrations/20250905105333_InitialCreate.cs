using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Kudos_Wall.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompanyValue",
                columns: table => new
                {
                    CompanyValueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ColourKudosTag = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyValue", x => x.CompanyValueId);
                });

            migrationBuilder.CreateTable(
                name: "Staff",
                columns: table => new
                {
                    StaffId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.StaffId);
                });

            migrationBuilder.CreateTable(
                name: "KudosSticker",
                columns: table => new
                {
                    KudosId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Body = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    GiverId = table.Column<int>(type: "int", nullable: false),
                    ReceiverId = table.Column<int>(type: "int", nullable: false),
                    CompanyIDValue = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KudosSticker", x => x.KudosId);
                    table.ForeignKey(
                        name: "FK_KudosSticker_CompanyValue_CompanyIDValue",
                        column: x => x.CompanyIDValue,
                        principalTable: "CompanyValue",
                        principalColumn: "CompanyValueId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KudosSticker_Staff_GiverId",
                        column: x => x.GiverId,
                        principalTable: "Staff",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KudosSticker_Staff_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "Staff",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReactionKudo",
                columns: table => new
                {
                    ReactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KudosIdPost = table.Column<int>(type: "int", nullable: false),
                    StaffIdPostedOnKudos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReactionKudo", x => x.ReactionId);
                    table.ForeignKey(
                        name: "FK_ReactionKudo_KudosSticker_KudosIdPost",
                        column: x => x.KudosIdPost,
                        principalTable: "KudosSticker",
                        principalColumn: "KudosId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReactionKudo_Staff_StaffIdPostedOnKudos",
                        column: x => x.StaffIdPostedOnKudos,
                        principalTable: "Staff",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "CompanyValue",
                columns: new[] { "CompanyValueId", "ColourKudosTag", "Name" },
                values: new object[,]
                {
                    { 1, "0000FF", "Integrity" },
                    { 2, "008000", "Teamwork" },
                    { 3, "FF0000", "Resilience" }
                });

            migrationBuilder.InsertData(
                table: "Staff",
                columns: new[] { "StaffId", "Name", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Muhammad Essat", "example-password", "Apprentice", "messat" },
                    { 2, "Alex Morgan", "example-password", "Manager", "alexm" },
                    { 3, "Jamie Parker", "example-password", "Apprentice", "jamiep" }
                });

            migrationBuilder.InsertData(
                table: "KudosSticker",
                columns: new[] { "KudosId", "Body", "CompanyIDValue", "CreatedAt", "GiverId", "ReceiverId" },
                values: new object[,]
                {
                    { 1, "Great teamwork on the last project!", 2, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2 },
                    { 2, "Impressive resilience during the deadline crunch.", 3, new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "ReactionKudo",
                columns: new[] { "ReactionId", "KudosIdPost", "StaffIdPostedOnKudos" },
                values: new object[] { 1, 1, 2 });

            migrationBuilder.CreateIndex(
                name: "IX_KudosSticker_CompanyIDValue",
                table: "KudosSticker",
                column: "CompanyIDValue");

            migrationBuilder.CreateIndex(
                name: "IX_KudosSticker_GiverId",
                table: "KudosSticker",
                column: "GiverId");

            migrationBuilder.CreateIndex(
                name: "IX_KudosSticker_ReceiverId",
                table: "KudosSticker",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_ReactionKudo_KudosIdPost",
                table: "ReactionKudo",
                column: "KudosIdPost");

            migrationBuilder.CreateIndex(
                name: "IX_ReactionKudo_StaffIdPostedOnKudos",
                table: "ReactionKudo",
                column: "StaffIdPostedOnKudos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReactionKudo");

            migrationBuilder.DropTable(
                name: "KudosSticker");

            migrationBuilder.DropTable(
                name: "CompanyValue");

            migrationBuilder.DropTable(
                name: "Staff");
        }
    }
}
