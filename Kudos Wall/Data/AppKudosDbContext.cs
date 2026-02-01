using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Kudos_Wall.Models;
using Microsoft.EntityFrameworkCore;

namespace Kudos_Wall.Data
{
    public class AppKudosDbContext : IdentityDbContext<ApplicationUser>
    {
        protected readonly IConfiguration? Configuration;
        //This reads the connection string from the app.developmentsettings.json
        //public AppKudosDbContext(IConfiguration configuration)
        //{
        //    Configuration = configuration;
        //}

        public AppKudosDbContext(DbContextOptions<AppKudosDbContext> options) : base(options)
        {
        }


        //Gets the value of connection string from KudosDb Json file

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (Configuration != null)
        //    {
        //        optionsBuilder.UseSqlServer(Configuration.GetConnectionString("KudosDb"));
        //    }
        //}

        //Entity creation in the database
        public DbSet<CompanyValue> CompanyValues { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<KudosSticker> KudosStickers { get; set; }

        public DbSet<ReactionKudo> ReactionKudos { get; set; }

        //Explicitly state on how create the model in database i.e. the schema
        //Seeding the database
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CompanyValue>()
                .ToTable("CompanyValue")
                .HasData(
                      new CompanyValue { CompanyValueId = 1, Name = "Integrity", ColourKudosTag = "F09660" },
                      new CompanyValue { CompanyValueId = 2, Name = "Teamwork", ColourKudosTag = "B2BA84" },
                      new CompanyValue { CompanyValueId = 3, Name = "Resilience", ColourKudosTag = "1ECD90" },
                      new CompanyValue { CompanyValueId = 4, Name = "Innovation", ColourKudosTag = "EC67A6" },
                      new CompanyValue { CompanyValueId = 5, Name = "Accountability", ColourKudosTag = "C3AA32" },
                      new CompanyValue { CompanyValueId = 6, Name = "Respect", ColourKudosTag = "2800E5" },
                      new CompanyValue { CompanyValueId = 7, Name = "Customer Focus", ColourKudosTag = "A6BE27" },
                      new CompanyValue { CompanyValueId = 8, Name = "Excellence", ColourKudosTag = "F39B6E" },
                      new CompanyValue { CompanyValueId = 9, Name = "Collaboration", ColourKudosTag = "6475CC" },
                      new CompanyValue { CompanyValueId = 10, Name = "Trust", ColourKudosTag = "81C3A9" }
                );

            //modelBuilder.Entity<Staff>()
            //    .ToTable("Staff")
            //    .Property(s => s.Avatar)
            //    .HasDefaultValue("https://media.istockphoto.com/id/1495088043/vector/user-profile-icon-avatar-or-person-icon-profile-picture-portrait-symbol-default-portrait.jpg?s=612x612&w=0&k=20&c=dhV2p1JwmloBTOaGAtaA3AW1KSnjsdMt7-U_3EZElZ0=");
                
           //modelBuilder.Entity<Staff>()     
           //     .HasData(
           //           new Staff
           //           {
           //               StaffId = 1,
           //               Name = "Muhammad Essat",
           //               Role = "Apprentice",
           //               Email = "muhammad.essat@blacklightsoftware.com",
           //               Username = "messat",
           //               Password = "example-password",
           //               Avatar = "https://images.g2crowd.com/uploads/vendor/image/359/13bbb369c8268754a786f3dce328f6ce.jpeg"
           //           },
           //             new Staff
           //             {
           //                 StaffId = 2,
           //                 Name = "Alex Morgan",
           //                 Role = "Manager",
           //                 Email = "alex.morgan@example.com",
           //                 Username = "alexm",
           //                 Password = "example-password",
           //                 Avatar = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTX-s-Tbt1K1rhp6DNidZ_FTrdxyzhwSifWdg&s"
           //             },
           //             new Staff
           //             {
           //                 StaffId = 3,
           //                 Name = "Jamie Parker",
           //                 Role = "Apprentice",
           //                 Email = "jamie.parker@example.com",
           //                 Username = "jamiep",
           //                 Password = "example-password",
           //                 Avatar = "https://upload.wikimedia.org/wikipedia/en/0/0c/Liverpool_FC.svg"
           //             },
           //              new Staff
           //              {
           //                  StaffId = 4,
           //                  Name = "Noah Reed",
           //                  Role = "Apprentice",
           //                  Email = "noah.reed@example.com",
           //                  Username = "noahr",
           //                  Password = "example-password",
           //                  Avatar = "https://images.g2crowd.com/uploads/vendor/image/359/13bbb369c8268754a786f3dce328f6ce.jpeg"
           //              },
           //               new Staff
           //               {
           //                   StaffId = 5,
           //                   Name = "Daniel Carter",
           //                   Role = "Manager",
           //                   Email = "daniel.carter@example.com",
           //                   Username = "danielc",
           //                   Password = "example-password",
           //                   Avatar = "https://as2.ftcdn.net/jpg/00/64/96/29/1000_F_64962998_hDIyfUASfUlCAscgL54c1jwm1qjMNCmu.jpg"
           //               },
           //                new Staff
           //                {
           //                    StaffId = 6,
           //                    Name = "Laura Stone",
           //                    Role = "Admin",
           //                    Email = "laura.stone@example.com",
           //                    Username = "lauras",
           //                    Password = "example-password"
           //                },
           //                 new Staff
           //                 {
           //                     StaffId = 7,
           //                     Name = "Harper Ellis",
           //                     Role = "Junior",
           //                     Email = "harper.ellis@example.com",
           //                     Username = "harpere",
           //                     Password = "example-password",
           //                     Avatar = "https://cdn-b.saashub.com/images/app/service_logos/200/hqur1f25chjb/large.png?1649850423"
           //                 },
           //                 new Staff
           //                 {
           //                     StaffId = 8,
           //                     Name = "Adam Brooks",
           //                     Role = "Software developer",
           //                     Email = "adam.brooks@example.com",
           //                     Username = "adamb",
           //                     Password = "example-password"
           //                 },
           //                 new Staff
           //                 {
           //                     StaffId = 9,
           //                     Name = "Rachel Taylor",
           //                     Role = "Project manager",
           //                     Email = "rachel.taylor@example.com",
           //                     Username = "rachelt",
           //                     Password = "example-password",
           //                     Avatar = "https://upload.wikimedia.org/wikipedia/commons/0/0e/BYD_Auto_Logo.svg"
           //                 },
           //                 new Staff
           //                 {
           //                     StaffId = 10,
           //                     Name = "Jordan Wells",
           //                     Role = "Senior Consultant",
           //                     Email = "jordan.wells@example.com",
           //                     Username = "jordanw",
           //                     Password = "example-password",
           //                     Avatar = "https://eu-images.contentstack.com/v3/assets/blt10e444bce2d36aa8/blt93753bd0e7404496/6525e8282365a642aaec8bd1/Sales-Team.jpg"
           //                 }


           //             );

            //creates the foreign key with fluent API 
            //Set up the Giver kudos with ASPNETUsers table        
            modelBuilder.Entity<KudosSticker>()
                    .ToTable("KudosSticker")
                    .HasOne(k => k.Giver)
                    .WithMany(s => s.GivenKudos)
                    .HasForeignKey(k => k.GiverId)
                    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<KudosSticker>()
                    .Property(k => k.CreatedAt)
                    .HasDefaultValueSql("GetDate()");

            modelBuilder.Entity<KudosSticker>()
                    .HasOne(k => k.Receiver)
                    .WithMany(s => s.ReceivedKudos)
                    .HasForeignKey(k => k.ReceiverId)
                    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<KudosSticker>()
                    .HasOne(k => k.CompanyVal)
                    .WithMany(s => s.StickerKudos)
                    .HasForeignKey(k => k.CompanyIDValue)
                    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<KudosSticker>()
                .ToTable("KudosSticker")
                .HasData(
                    new KudosSticker
                    {
                        KudosId = 1,
                        Body = "Great teamwork on the last project!",
                        CreatedAt = new DateTime(2025, 1, 16),
                        GiverId = "06ef40a7-97e1-4bf1-ae35-bd2d9745cc1e",      // Jordan Wells
                        ReceiverId = "38788fd7-5c92-4875-8101-da4d7aa1f67c",    // Laura Stone
                        CompanyIDValue = 2
                    },
                    new KudosSticker
                    {
                        KudosId = 2,
                        Body = "Impressive resilience during the deadline crunch.",
                        CreatedAt = new DateTime(2025, 2, 10),
                        GiverId = "42752271-8e0a-4040-b496-e85285c93631",       // Laura Stone
                        ReceiverId = "46c04775-208a-43c7-9321-0fe9507a2cab",    // Jamie Parker
                        CompanyIDValue = 3
                    },
                    new KudosSticker
                    {
                        KudosId = 3,
                        Body = "Excellent code review!",
                        CreatedAt = new DateTime(2025, 3, 5),
                        GiverId = "476e9556-63b6-41be-ae1c-39571532b493",       // Harper Ellis
                        ReceiverId = "9c016857-5bf9-472b-ba20-646148693b81",    // Jordan Wells
                        CompanyIDValue = 4
                    },
                    new KudosSticker
                    {
                        KudosId = 4,
                        Body = "Thanks for the design help.",
                        CreatedAt = new DateTime(2025, 3, 12),
                        GiverId = "a077233f-7a08-4922-9baf-2c508f86e046",       // Noah Reed
                        ReceiverId = "a1cf4b34-46f1-4d5c-8044-03092c2526c3",    // Rachel Taylor
                        CompanyIDValue = 7
                    },
                    new KudosSticker
                    {
                        KudosId = 5,
                        Body = "Great support during deployment.",
                        CreatedAt = new DateTime(2025, 4, 1),
                        GiverId = "abbc119f-d37c-48fb-b719-860a41f2b604",       // Adam Brooks
                        ReceiverId = "e2b6a63b-62d0-47c2-9dce-9687ba1eb170",    // Daniel Carter
                        CompanyIDValue = 5
                    },
                    new KudosSticker
                    {
                        KudosId = 6,
                        Body = "Appreciate your HR guidance.",
                        CreatedAt = new DateTime(2025, 4, 8),
                        GiverId = "38788fd7-5c92-4875-8101-da4d7aa1f67c",       // Alex Morgan
                        ReceiverId = "42752271-8e0a-4040-b496-e85285c93631",    // Daniel Carter
                        CompanyIDValue = 6
                    },
                    new KudosSticker
                    {
                        KudosId = 7,
                        Body = "Outstanding QA work!",
                        CreatedAt = new DateTime(2025, 4, 15),
                        GiverId = "9c016857-5bf9-472b-ba20-646148693b81",       // Jamie Parker
                        ReceiverId = "a1cf4b34-46f1-4d5c-8044-03092c2526c3",    // Daniel Carter
                        CompanyIDValue = 7
                    },
                    new KudosSticker
                    {
                        KudosId = 8,
                        Body = "Great leadership in the sprint.",
                        CreatedAt = new DateTime(2025, 4, 22),
                        GiverId = "e2b6a63b-62d0-47c2-9dce-9687ba1eb170",       // Muhammad Essat
                        ReceiverId = "a1cf4b34-46f1-4d5c-8044-03092c2526c3",    // Laura Stone
                        CompanyIDValue = 9
                    },
                    new KudosSticker
                    {
                        KudosId = 9,
                        Body = "Thanks for the quick bug fix.",
                        CreatedAt = new DateTime(2025, 5, 1),
                        GiverId = "9c016857-5bf9-472b-ba20-646148693b81",       // Daniel Carter
                        ReceiverId = "42752271-8e0a-4040-b496-e85285c93631",    // Noah Reed
                        CompanyIDValue = 10
                    },
                    new KudosSticker
                    {
                        KudosId = 10,
                        Body = "Excellent documentation.",
                        CreatedAt = new DateTime(2025, 5, 8),
                        GiverId = "9c016857-5bf9-472b-ba20-646148693b81",       // Rachel Taylor
                        ReceiverId = "38788fd7-5c92-4875-8101-da4d7aa1f67c",    // Adam Brooks
                        CompanyIDValue = 4
                    },
                    new KudosSticker
                    {
                        KudosId = 11,
                        Body = "Great product vision.",
                        CreatedAt = new DateTime(2025, 5, 15),
                        GiverId = "42752271-8e0a-4040-b496-e85285c93631",       // Laura Stone
                        ReceiverId = "06ef40a7-97e1-4bf1-ae35-bd2d9745cc1e",    // Muhammad Essat
                        CompanyIDValue = 8
                    },
                    new KudosSticker
                    {
                        KudosId = 12,
                        Body = "Thanks for onboarding help.",
                        CreatedAt = new DateTime(2025, 5, 22),
                        GiverId = "a077233f-7a08-4922-9baf-2c508f86e046",      // Jordan Wells
                        ReceiverId = "38788fd7-5c92-4875-8101-da4d7aa1f67c",   // Alex Morgan
                        CompanyIDValue = 7
                    }
                );

            //configured the reaction kudos table with foreign keys

            modelBuilder.Entity<ReactionKudo>()
                    .ToTable("ReactionKudo")
                    .HasOne(e => e.Kudos)
                    .WithMany(k => k.ReactionKudos)
                    .HasForeignKey(s => s.KudosIdPost)
                    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReactionKudo>()
                    .HasOne(e => e.Staff)
                    .WithMany(k => k.Reactions)
                    .HasForeignKey(s => s.StaffIdPostedOnKudos)
                    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReactionKudo>()
                    .ToTable("ReactionKudo")
                    .HasData(
                        new ReactionKudo
                        {
                            ReactionId = 1,
                            KudosIdPost = 1,
                            StaffIdPostedOnKudos = "42752271-8e0a-4040-b496-e85285c93631", // Laura Stone
                            LikesCounter = 1
                        },
                        new ReactionKudo
                        {
                            ReactionId = 2,
                            KudosIdPost = 2,
                            StaffIdPostedOnKudos = "42752271-8e0a-4040-b496-e85285c93631", // Jamie Parker
                            LikesCounter = 1
                        },
                        new ReactionKudo
                        {
                            ReactionId = 3,
                            KudosIdPost = 3,
                            StaffIdPostedOnKudos = "42752271-8e0a-4040-b496-e85285c93631", // Harper Ellis
                            LikesCounter = 1
                        },
                        new ReactionKudo
                        {
                            ReactionId = 4,
                            KudosIdPost = 4,
                            StaffIdPostedOnKudos = "38788fd7-5c92-4875-8101-da4d7aa1f67c", // Noah Reed
                            LikesCounter = 1
                        },
                        new ReactionKudo
                        {
                            ReactionId = 5,
                            KudosIdPost = 5,
                            StaffIdPostedOnKudos = "38788fd7-5c92-4875-8101-da4d7aa1f67c", // Rachel Taylor
                            LikesCounter = 1
                        },
                        new ReactionKudo
                        {
                            ReactionId = 6,
                            KudosIdPost = 6,
                            StaffIdPostedOnKudos = "38788fd7-5c92-4875-8101-da4d7aa1f67c", // Adam Brooks
                            LikesCounter = 1
                        },
                        new ReactionKudo
                        {
                            ReactionId = 7,
                            KudosIdPost = 7,
                            StaffIdPostedOnKudos = "38788fd7-5c92-4875-8101-da4d7aa1f67c", // Daniel Carter
                            LikesCounter = 1
                        },
                        new ReactionKudo
                        {
                            ReactionId = 8,
                            KudosIdPost = 8,
                            StaffIdPostedOnKudos = "38788fd7-5c92-4875-8101-da4d7aa1f67c", // Alex Morgan
                            LikesCounter = 1
                        },
                        new ReactionKudo
                        {
                            ReactionId = 9,
                            KudosIdPost = 9,
                            StaffIdPostedOnKudos = "38788fd7-5c92-4875-8101-da4d7aa1f67c", // Muhammad Essat
                            LikesCounter = 1
                        },
                        new ReactionKudo
                        {
                            ReactionId = 10,
                            KudosIdPost = 10,
                            StaffIdPostedOnKudos = "38788fd7-5c92-4875-8101-da4d7aa1f67c", // Jordan Wells
                            LikesCounter = 1
                        }
                    );



        }
    }
}
