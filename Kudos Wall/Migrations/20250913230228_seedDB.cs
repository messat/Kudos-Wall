using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Kudos_Wall.Migrations
{
    /// <inheritdoc />
    public partial class seedDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.InsertData(
            //    table: "KudosSticker",
            //    columns: new[] { "KudosId", "Body", "CompanyIDValue", "CreatedAt", "GiverId", "ReceiverId" },
            //    values: new object[,]
            //    {
            //        { 1, "Great teamwork on the last project!", 2, new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "06ef40a7-97e1-4bf1-ae35-bd2d9745cc1e", "38788fd7-5c92-4875-8101-da4d7aa1f67c" },
            //        { 2, "Impressive resilience during the deadline crunch.", 3, new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "42752271-8e0a-4040-b496-e85285c93631", "46c04775-208a-43c7-9321-0fe9507a2cab" },
            //        { 3, "Excellent code review!", 4, new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "476e9556-63b6-41be-ae1c-39571532b493", "9c016857-5bf9-472b-ba20-646148693b81" },
            //        { 4, "Thanks for the design help.", 7, new DateTime(2025, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "a077233f-7a08-4922-9baf-2c508f86e046", "a1cf4b34-46f1-4d5c-8044-03092c2526c3" },
            //        { 5, "Great support during deployment.", 5, new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "abbc119f-d37c-48fb-b719-860a41f2b604", "e2b6a63b-62d0-47c2-9dce-9687ba1eb170" },
            //        { 6, "Appreciate your HR guidance.", 6, new DateTime(2025, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "38788fd7-5c92-4875-8101-da4d7aa1f67c", "42752271-8e0a-4040-b496-e85285c93631" },
            //        { 7, "Outstanding QA work!", 7, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "9c016857-5bf9-472b-ba20-646148693b81", "a1cf4b34-46f1-4d5c-8044-03092c2526c3" },
            //        { 8, "Great leadership in the sprint.", 9, new DateTime(2025, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "e2b6a63b-62d0-47c2-9dce-9687ba1eb170", "a1cf4b34-46f1-4d5c-8044-03092c2526c3" },
            //        { 9, "Thanks for the quick bug fix.", 10, new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "9c016857-5bf9-472b-ba20-646148693b81", "42752271-8e0a-4040-b496-e85285c93631" },
            //        { 10, "Excellent documentation.", 4, new DateTime(2025, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "9c016857-5bf9-472b-ba20-646148693b81", "38788fd7-5c92-4875-8101-da4d7aa1f67c" },
            //        { 11, "Great product vision.", 8, new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "42752271-8e0a-4040-b496-e85285c93631", "06ef40a7-97e1-4bf1-ae35-bd2d9745cc1e" },
            //        { 12, "Thanks for onboarding help.", 7, new DateTime(2025, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "a077233f-7a08-4922-9baf-2c508f86e046", "38788fd7-5c92-4875-8101-da4d7aa1f67c" }
            //    });

            //migrationBuilder.InsertData(
            //    table: "ReactionKudo",
            //    columns: new[] { "ReactionId", "KudosIdPost", "LikesCounter", "StaffIdPostedOnKudos" },
            //    values: new object[,]
            //    {
            //        { 1, 1, 1, "42752271-8e0a-4040-b496-e85285c93631" },
            //        { 2, 2, 1, "42752271-8e0a-4040-b496-e85285c93631" },
            //        { 3, 3, 1, "42752271-8e0a-4040-b496-e85285c93631" },
            //        { 4, 4, 1, "38788fd7-5c92-4875-8101-da4d7aa1f67c" },
            //        { 5, 5, 1, "38788fd7-5c92-4875-8101-da4d7aa1f67c" },
            //        { 6, 6, 1, "38788fd7-5c92-4875-8101-da4d7aa1f67c" },
            //        { 7, 7, 1, "38788fd7-5c92-4875-8101-da4d7aa1f67c" },
            //        { 8, 8, 1, "38788fd7-5c92-4875-8101-da4d7aa1f67c" },
            //        { 9, 9, 1, "38788fd7-5c92-4875-8101-da4d7aa1f67c" },
            //        { 10, 10, 1, "38788fd7-5c92-4875-8101-da4d7aa1f67c" }
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                keyValue: 1);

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
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 2);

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
        }
    }
}
