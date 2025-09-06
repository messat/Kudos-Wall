using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kudos_Wall.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffAvatar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Avatar",
                table: "Staff",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "https://media.istockphoto.com/id/1495088043/vector/user-profile-icon-avatar-or-person-icon-profile-picture-portrait-symbol-default-portrait.jpg?s=612x612&w=0&k=20&c=dhV2p1JwmloBTOaGAtaA3AW1KSnjsdMt7-U_3EZElZ0=");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 1,
                column: "ColourKudosTag",
                value: "F09660");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 2,
                column: "ColourKudosTag",
                value: "B2BA84");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 3,
                column: "ColourKudosTag",
                value: "1ECD90");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 4,
                column: "ColourKudosTag",
                value: "EC67A6");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 5,
                column: "ColourKudosTag",
                value: "C3AA32");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 6,
                column: "ColourKudosTag",
                value: "2800E5");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 7,
                column: "ColourKudosTag",
                value: "A6BE27");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 8,
                column: "ColourKudosTag",
                value: "F39B6E");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 9,
                column: "ColourKudosTag",
                value: "6475CC");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 10,
                column: "ColourKudosTag",
                value: "81C3A9");

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 3,
                column: "CompanyIDValue",
                value: 4);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 4,
                column: "CompanyIDValue",
                value: 7);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 5,
                column: "CompanyIDValue",
                value: 5);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 6,
                column: "CompanyIDValue",
                value: 6);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 7,
                column: "CompanyIDValue",
                value: 7);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 8,
                column: "CompanyIDValue",
                value: 9);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 9,
                column: "CompanyIDValue",
                value: 10);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 10,
                column: "CompanyIDValue",
                value: 4);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 11,
                column: "CompanyIDValue",
                value: 8);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 12,
                column: "CompanyIDValue",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 1,
                column: "Avatar",
                value: "https://images.g2crowd.com/uploads/vendor/image/359/13bbb369c8268754a786f3dce328f6ce.jpeg");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 2,
                column: "Avatar",
                value: "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTX-s-Tbt1K1rhp6DNidZ_FTrdxyzhwSifWdg&s");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 3,
                column: "Avatar",
                value: "https://upload.wikimedia.org/wikipedia/en/0/0c/Liverpool_FC.svg");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 4,
                column: "Avatar",
                value: "https://images.g2crowd.com/uploads/vendor/image/359/13bbb369c8268754a786f3dce328f6ce.jpeg");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 5,
                column: "Avatar",
                value: "https://as2.ftcdn.net/jpg/00/64/96/29/1000_F_64962998_hDIyfUASfUlCAscgL54c1jwm1qjMNCmu.jpg");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 6,
                column: "Avatar",
                value: "https://media.istockphoto.com/id/1495088043/vector/user-profile-icon-avatar-or-person-icon-profile-picture-portrait-symbol-default-portrait.jpg?s=612x612&w=0&k=20&c=dhV2p1JwmloBTOaGAtaA3AW1KSnjsdMt7-U_3EZElZ0=");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 7,
                column: "Avatar",
                value: "https://cdn-b.saashub.com/images/app/service_logos/200/hqur1f25chjb/large.png?1649850423");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 8,
                column: "Avatar",
                value: "https://media.istockphoto.com/id/1495088043/vector/user-profile-icon-avatar-or-person-icon-profile-picture-portrait-symbol-default-portrait.jpg?s=612x612&w=0&k=20&c=dhV2p1JwmloBTOaGAtaA3AW1KSnjsdMt7-U_3EZElZ0=");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 9,
                column: "Avatar",
                value: "https://upload.wikimedia.org/wikipedia/commons/0/0e/BYD_Auto_Logo.svg");

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 10,
                column: "Avatar",
                value: "https://eu-images.contentstack.com/v3/assets/blt10e444bce2d36aa8/blt93753bd0e7404496/6525e8282365a642aaec8bd1/Sales-Team.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Avatar",
                table: "Staff");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 1,
                column: "ColourKudosTag",
                value: "0000FF");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 2,
                column: "ColourKudosTag",
                value: "008000");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 3,
                column: "ColourKudosTag",
                value: "FF0000");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 4,
                column: "ColourKudosTag",
                value: "FFA500");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 5,
                column: "ColourKudosTag",
                value: "800080");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 6,
                column: "ColourKudosTag",
                value: "FFC0CB");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 7,
                column: "ColourKudosTag",
                value: "00CED1");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 8,
                column: "ColourKudosTag",
                value: "FFD700");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 9,
                column: "ColourKudosTag",
                value: "A52A2A");

            migrationBuilder.UpdateData(
                table: "CompanyValue",
                keyColumn: "CompanyValueId",
                keyValue: 10,
                column: "ColourKudosTag",
                value: "228B22");

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 3,
                column: "CompanyIDValue",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 4,
                column: "CompanyIDValue",
                value: 2);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 5,
                column: "CompanyIDValue",
                value: 3);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 6,
                column: "CompanyIDValue",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 7,
                column: "CompanyIDValue",
                value: 2);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 8,
                column: "CompanyIDValue",
                value: 3);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 9,
                column: "CompanyIDValue",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 10,
                column: "CompanyIDValue",
                value: 2);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 11,
                column: "CompanyIDValue",
                value: 3);

            migrationBuilder.UpdateData(
                table: "KudosSticker",
                keyColumn: "KudosId",
                keyValue: 12,
                column: "CompanyIDValue",
                value: 1);
        }
    }
}
