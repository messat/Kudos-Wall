using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kudos_Wall.Migrations
{
    /// <inheritdoc />
    public partial class AddLikesCounter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LikesCounter",
                table: "ReactionKudo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 1,
                column: "LikesCounter",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 2,
                column: "LikesCounter",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 3,
                column: "LikesCounter",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 4,
                column: "LikesCounter",
                value: 3);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 5,
                column: "LikesCounter",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 6,
                column: "LikesCounter",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 7,
                column: "LikesCounter",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 8,
                column: "LikesCounter",
                value: 1);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 9,
                column: "LikesCounter",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ReactionKudo",
                keyColumn: "ReactionId",
                keyValue: 10,
                column: "LikesCounter",
                value: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LikesCounter",
                table: "ReactionKudo");
        }
    }
}
