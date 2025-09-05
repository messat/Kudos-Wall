using Kudos_Wall.Models;
using Microsoft.EntityFrameworkCore;

namespace Kudos_Wall.Data
{
    public class AppKudosDbContext : DbContext
    {
        protected readonly IConfiguration Configuration;
        //This reads the connection string from the app.developmentsettings.json
        public AppKudosDbContext(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        //Gets the value of connection string from KudosDb Json file
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Configuration.GetConnectionString("KudosDb"));
        }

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
                      new CompanyValue { CompanyValueId = 1, Name = "Integrity", ColourKudosTag = "0000FF" },
                      new CompanyValue { CompanyValueId = 2, Name = "Teamwork", ColourKudosTag = "008000" },
                      new CompanyValue { CompanyValueId = 3, Name = "Resilience", ColourKudosTag = "FF0000" }
                );

            modelBuilder.Entity<Staff>()
                .ToTable("Staff")
                .HasData(
                      new Staff
                      {
                          StaffId = 1,
                          Name = "Muhammad Essat",
                          Role = "Apprentice",
                          Email = "muhammad.essat@blacklightsoftware.com",
                          Username = "messat",
                          Password = "example-password"
                      },
                        new Staff
                        {
                            StaffId = 2,
                            Name = "Alex Morgan",
                            Role = "Manager",
                            Email = "alex.morgan@example.com",
                            Username = "alexm",
                            Password = "example-password"
                        },
                        new Staff
                        {
                            StaffId = 3,
                            Name = "Jamie Parker",
                            Role = "Apprentice",
                            Email = "jamie.parker@example.com",
                            Username = "jamiep",
                            Password = "example-password"
                        }
                        );

            //creates the foreign key with fluent API 
                    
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
                        CreatedAt = new DateTime(2024, 1, 15),
                        GiverId = 1,         // Muhammad Essat
                        ReceiverId = 2,      // Alex Morgan
                        CompanyIDValue = 2   // Teamwork
                    },
                    new KudosSticker
                    {
                        KudosId = 2,
                        Body = "Impressive resilience during the deadline crunch.",
                        CreatedAt = new DateTime(2024, 2, 10),
                        GiverId = 2,         // Alex Morgan
                        ReceiverId = 3,      // Jamie Parker
                        CompanyIDValue = 3   // Resilience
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
                            StaffIdPostedOnKudos = 2,  
                            likesCounter = 1
                        }
                    );



        }
    }
}
