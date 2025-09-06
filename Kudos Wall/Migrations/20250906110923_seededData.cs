using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Kudos_Wall.Migrations
{
    /// <inheritdoc />
    public partial class seededData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CompanyValue",
                columns: new[] { "CompanyValueId", "ColourKudosTag", "Name" },
                values: new object[,]
                {
                    { 4, "FFA500", "Innovation" },
                    { 5, "800080", "Accountability" },
                    { 6, "FFC0CB", "Respect" },
                    { 7, "00CED1", "Customer Focus" },
                    { 8, "FFD700", "Excellence" },
                    { 9, "A52A2A", "Collaboration" },
                    { 10, "228B22", "Trust" }
                });

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.InsertData(
                table: "ReactionKudo",
                columns: new[] { "ReactionId", "KudosIdPost", "StaffIdPostedOnKudos" },
                values: new object[] { 2, 2, 3 });

            migrationBuilder.InsertData(
                table: "Staff",
                columns: new[] { "StaffId", "Email", "Name", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 4, "noah.reed@example.com", "Noah Reed", "example-password", "Apprentice", "noahr" },
                    { 5, "daniel.carter@example.com", "Daniel Carter", "example-password", "Manager", "danielc" },
                    { 6, "laura.stone@example.com", "Laura Stone", "example-password", "Admin", "lauras" },
                    { 7, "harper.ellis@example.com", "Harper Ellis", "example-password", "Junior", "harpere" },
                    { 8, "adam.brooks@example.com", "Adam Brooks", "example-password", "Software developer", "adamb" },
                    { 9, "rachel.taylor@example.com", "Rachel Taylor", "example-password", "Project manager", "rachelt" },
                    { 10, "jordan.wells@example.com", "Jordan Wells", "example-password", "Senior Consultant", "jordanw" }
                });

            migrationBuilder.InsertData(
                table: "KudosSticker",
                columns: new[] { "KudosId", "Body", "CompanyIDValue", "CreatedAt", "GiverId", "ReceiverId" },
                values: new object[,]
                {
                    { 3, "Excellent code review!", 1, new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1 },
                    { 4, "Thanks for the design help.", 2, new DateTime(2025, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 6 },
                    { 5, "Great support during deployment.", 3, new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 9 },
                    { 6, "Appreciate your HR guidance.", 1, new DateTime(2025, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 5 },
                    { 7, "Outstanding QA work!", 2, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 5 },
                    { 8, "Great leadership in the sprint.", 3, new DateTime(2025, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 2 },
                    { 9, "Thanks for the quick bug fix.", 1, new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 4 },
                    { 10, "Excellent documentation.", 2, new DateTime(2025, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 8 },
                    { 11, "Great product vision.", 3, new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 10 },
                    { 12, "Thanks for onboarding help.", 1, new DateTime(2025, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 7 }
                });

            migrationBuilder.InsertData(
                table: "ReactionKudo",
                columns: new[] { "ReactionId", "KudosIdPost", "StaffIdPostedOnKudos" },
                values: new object[,]
                {
                    { 3, 3, 4 },
                    { 4, 4, 5 },
                    { 5, 5, 6 },
                    { 6, 6, 7 },
                    { 7, 7, 8 },
                    { 8, 8, 9 },
                    { 9, 9, 10 },
                    { 10, 10, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
