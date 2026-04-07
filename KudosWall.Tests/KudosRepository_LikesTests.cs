using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Kudos_Wall.Repositories;

namespace KudosWall.Tests
{
    [TestFixture]
    public class KudosRepository_LikesTests
    {
        private static AppKudosDbContext CreateTestDbContext()
        {
            var dbOptions = new DbContextOptionsBuilder<AppKudosDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // unique per test
                .Options;

            return new AppKudosDbContext(dbOptions);
        }

        private static ApplicationUser CreateUser(string userId, string name)
        {
            return new ApplicationUser
            {
                Id = userId,
                Name = name,
                UserName = $"{name.Replace(" ", ".").ToLower()}@blacklighttest.com",
                Email = $"{name.Replace(" ", ".").ToLower()}@blacklighttest.com"
            };
        }

        private static KudosSticker CreateKudos(int kudosId, string giverId, string receiverId)
        {
            return new KudosSticker
            {
                KudosId = kudosId,
                Body = "Well done!",
                GiverId = giverId,
                ReceiverId = receiverId,
                CompanyIDValue = 1,
                CreatedAt = DateTime.UtcNow
            };
        }

        [Test]
        public async Task AddLikeToKudos_ReturnsFalse_WhenKudosDoesNotExist()
        {
            // Arrange
            await using var dbContext = CreateTestDbContext();
            var repositoryContext = new KudosRepository(dbContext);

            var missingKudosId = 579;
            var staffTryingToLike = "staff-89748";

            // Act
            var result = await repositoryContext.AddLikeToKudos(missingKudosId, staffTryingToLike);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.ReactionKudos.CountAsync(), Is.EqualTo(0));
        }


        [Test]
        public async Task AddLikeToKudos_ReturnsFalse_WhenUserTriesToLikeOwnKudos()
        {
            // Arrange
            await using var dbContext = CreateTestDbContext();

            var giverId = "staff-125";
            var receiverId = "staff-896";

            dbContext.Users.Add(CreateUser(giverId, "Muhammad Essat"));
            dbContext.Users.Add(CreateUser(receiverId, "Alex Morgan"));

            dbContext.KudosStickers.Add(CreateKudos(1, giverId, receiverId));
            await dbContext.SaveChangesAsync();

            var repository = new KudosRepository(dbContext);

            // Act (giver tries to like their own kudos)
            var result = await repository.AddLikeToKudos(1, giverId);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.ReactionKudos.CountAsync(), Is.EqualTo(0));
        }



        [Test]
        public async Task AddLikeToKudos_ReturnsFalse_WhenUserAlreadyLikedThisKudos()
        {
            // Arrange
            await using var dbContext = CreateTestDbContext();

            var giverStaffId = "staff-934";
            var receiverStaffId = "staff-897";
            //When the user is attempting to like a kudos
            var staffTryingToLikeId = "staff-101"; 

            dbContext.KudosStickers.Add(CreateKudos(1, giverStaffId, receiverStaffId));

            // Seed an existing like by the same staff member
            dbContext.ReactionKudos.Add(new ReactionKudo
            {
                KudosIdPost = 1,
                StaffIdPostedOnKudos = staffTryingToLikeId,
                LikesCounter = 1
            });

            await dbContext.SaveChangesAsync();

            var repositoryContext = new KudosRepository(dbContext);

            // Act
            var result = await repositoryContext.AddLikeToKudos(1, staffTryingToLikeId);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(await dbContext.ReactionKudos.CountAsync(), Is.EqualTo(1));
        }


        [Test]
        public async Task AddLikeToKudos_ReturnsTrue_AndCreatesReaction_WhenAllowed()
        {
            // Arrange
            await using var dbContext = CreateTestDbContext();
            var kudosRepository = new KudosRepository(dbContext);

    
            var kudosGiverUserId = "staff-738";
            var kudosReceiverUserId = "staff-968";
            //User who is going to give the like
            var likingUserId = "staff-432"; 

            dbContext.KudosStickers.Add(CreateKudos(1, kudosGiverUserId,kudosReceiverUserId));

            await dbContext.SaveChangesAsync();

            // Act
            var isLikeAdded = await kudosRepository.AddLikeToKudos(1, likingUserId);

            // Assert
            Assert.That(isLikeAdded, Is.True);

            // Assert
            var savedReaction = await dbContext.ReactionKudos.SingleAsync();
            Assert.That(savedReaction.KudosIdPost, Is.EqualTo(1));
            Assert.That(savedReaction.StaffIdPostedOnKudos, Is.EqualTo(likingUserId));
            Assert.That(savedReaction.LikesCounter, Is.EqualTo(1));
        }
    }
}
