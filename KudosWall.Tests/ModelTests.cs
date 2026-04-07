using NUnit.Framework;
using Kudos_Wall.Models;

namespace KudosWall.Tests
{
    public class ModelTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void CompanyModelCheck()
        {
            var newCompanyValue = new CompanyValue
            {
                CompanyValueId = 1,
                Name = "Integrity",
                ColourKudosTag = "F09660"
            };

            Assert.AreEqual(1, newCompanyValue.CompanyValueId);
            Assert.AreEqual("Integrity", newCompanyValue.Name);
            Assert.AreEqual("F09660", newCompanyValue.ColourKudosTag);
        }

        [Test]
        public void UserModelCheck()
        {
            var newUser = new ApplicationUser
            {
                Name = "Muhammad Essat",
                Role = "Apprentice",
                Avatar = "https://toppng.com/uploads/preview/ferrari-emblem-logo-vector-11574121617ycsermualj.png",
                UserName = "muhammad.essat@blacklightsoftware.com",
                Email = "muhammad.essat@blacklightsoftware.com",
                PasswordHash = "Blacklight1",
            };

            Assert.AreEqual("Muhammad Essat", newUser.Name);
            Assert.AreEqual("muhammad.essat@blacklightsoftware.com", newUser.Email);
            Assert.AreEqual("Blacklight1", newUser.PasswordHash);
        }

        [Test]
        public void KudosStickerCheck()
        {
            var newKudos = new KudosSticker
            {
                KudosId = 1,
                Body = "Well Done for passing the PL-200 Exam.",
                GiverId = "42752271-8e0a-4040-b496-e85285c93631",
                ReceiverId = "38788fd7-5c92-4875-8101-da4d7aa1f67c",
                CompanyIDValue = 1,
            };

            Assert.AreEqual(1, newKudos.KudosId);
            Assert.That(newKudos.GiverId, Is.TypeOf<string>());
            Assert.That(newKudos.CompanyIDValue, Is.TypeOf<int>());
            Assert.That(newKudos.CreatedAt, Is.TypeOf<DateTime>());
        }

        [Test]
        public void ReactionKudosCheck()
        {
            var newReaction = new ReactionKudo
            {
                ReactionId = 3,
                KudosIdPost = 2,
                StaffIdPostedOnKudos = "42752271-8e0a-4040-b496-e85285c93631",
                LikesCounter = 0
            };
            Assert.That(newReaction.KudosIdPost, Is.TypeOf<int>());
            Assert.That(newReaction.StaffIdPostedOnKudos, Is.TypeOf<string>());
        }


    }
}