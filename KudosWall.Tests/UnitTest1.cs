using NUnit.Framework;
using Kudos_Wall.Models;

namespace KudosWall.Tests
{
    public class Tests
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
    }
}