using Kudos_Wall.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kudos_Wall.Migrations
{
    /// <summary>
    /// The seedDB migration adds sample kudos that point at ten users, but no
    /// migration ever created those users, so seedDB failed on an empty database.
    /// This migration adds them first. Its date is set just before seedDB so that
    /// it runs before it. On a database that already has the users it does nothing.
    /// The users have no password, so nobody can sign in as them.
    /// </summary>
    [DbContext(typeof(AppKudosDbContext))]
    [Migration("20250913230000_AddUsersForSeedData")]
    public partial class AddUsersForSeedData : Migration
    {
        private const string DefaultAvatar = "https://media.istockphoto.com/id/1495088043/vector/user-profile-icon-avatar-or-person-icon-profile-picture-portrait-symbol-default-portrait.jpg?s=612x612&w=0&k=20&c=dhV2p1JwmloBTOaGAtaA3AW1KSnjsdMt7-U_3EZElZ0=";

        // The names are made up, apart from the author's.
        private static readonly (string Id, string Name, string Role, string Avatar)[] SeedUsers =
        {
            ("06ef40a7-97e1-4bf1-ae35-bd2d9745cc1e", "Daniel Carter", "Manager", "https://static.thenounproject.com/png/521688-200.png"),
            ("38788fd7-5c92-4875-8101-da4d7aa1f67c", "Muhammad Essat", "Apprentice", "https://img.favpng.com/24/5/11/microsoft-logo-information-png-favpng-mNUNNAn4AsQ14GFF26KY80pBh.jpg"),
            ("42752271-8e0a-4040-b496-e85285c93631", "Harper Ellis", "Junior", "https://media.istockphoto.com/id/1356778093/vector/delicious-burger-flat-logo-icon-sticker-vector.jpg?s=612x612&w=0&k=20&c=KhrQagy_iVz9nzWLZ_EIy9-zIkVexVhqbpZSbKfFRuI="),
            ("46c04775-208a-43c7-9321-0fe9507a2cab", "Laura Stone", "Admin", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSSRFcCFHbqM_CaabN2GSSXZj9lJufW2wEQXA&s"),
            ("476e9556-63b6-41be-ae1c-39571532b493", "Ivan Grant", "Junior", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTPDlBFvx_CReuwrZJASHLGLIR0i4RwaYUSWw&s"),
            ("9c016857-5bf9-472b-ba20-646148693b81", "Sophie Evans", "Software developer", "https://www.shutterstock.com/image-vector/rock-mountain-climbing-logo-template-260nw-1419661313.jpg"),
            ("a077233f-7a08-4922-9baf-2c508f86e046", "Jordan Wells", "Sales Consultant", DefaultAvatar),
            ("a1cf4b34-46f1-4d5c-8044-03092c2526c3", "Noah Reed", "Apprentice", "https://img.favpng.com/4/8/3/royalty-free-passport-nationality-vector-graphics-illustration-png-favpng-3HL2KjBe8uiiparxuYrj5g6vG.jpg"),
            ("abbc119f-d37c-48fb-b719-860a41f2b604", "Alex Morgan", "Manager", "https://www.citypng.com/public/uploads/preview/bmw-car-logo-735811696610457s9siw7ivja.png?v=2025062200"),
            ("e2b6a63b-62d0-47c2-9dce-9687ba1eb170", "Jamie Parker", "Apprentice", "https://c8.alamy.com/comp/CTNPRD/liverpool-football-club-logo-CTNPRD.jpg"),
        };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var user in SeedUsers)
            {
                var email = user.Name.ToLowerInvariant().Replace(' ', '.') + "@example.com";
                var normalisedEmail = email.ToUpperInvariant();
                var securityStamp = user.Id.Replace("-", string.Empty).ToUpperInvariant();

                migrationBuilder.Sql($@"
IF NOT EXISTS (SELECT 1 FROM [AspNetUsers] WHERE [Id] = N'{user.Id}')
    INSERT INTO [AspNetUsers]
        ([Id], [Name], [Role], [Avatar], [UserName], [NormalizedUserName], [Email], [NormalizedEmail],
         [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber],
         [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount])
    VALUES
        (N'{user.Id}', N'{user.Name}', N'{user.Role}', N'{user.Avatar}', N'{email}', N'{normalisedEmail}', N'{email}', N'{normalisedEmail}',
         0, NULL, N'{securityStamp}', N'{user.Id}', NULL,
         0, 0, NULL, 1, 0);");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Nothing to undo, on purpose. On a database that had these users
            // before this migration ran, they are real accounts and must stay.
        }
    }
}
