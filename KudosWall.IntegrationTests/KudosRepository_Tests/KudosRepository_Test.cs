using FluentAssertions;
using Kudos_Wall.Models;
using Microsoft.EntityFrameworkCore;

namespace KudosWall.IntegrationTests;

[TestFixture]
public class KudosRepository_Test : DbConnectionIntegrationTest

{
    [Test]
    public async Task GetAllKudosStickers_ReturnsListOrderByCreatedAt()
    {
        //Act
        var result = await KudosRepoTest.GetAllKudosStickers();

        //Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.Ordered.Descending.By("CreatedAt"));
    }

    [Test]
    public async Task FilterKudosStickersByAllKudosGiveToMe_ReturnsListOfKudosGivenToMe()
    {
        var myStaffId = "38788fd7-5c92-4875-8101-da4d7aa1f67c";
        //Act
        var result = await KudosRepoTest.GetFilteredOptions("6", myStaffId);

        //Assert
        Assert.That(result, Is.Not.Null);
        result.Should().HaveCount(3);
        Assert.That(result.All(k => k.ReceiverId == myStaffId), Is.True);
    }

    [Test]
    public async Task SearchByKudosBody_ReturnsKudosListMatchingToSearchTerm()
    {
        //Act
        var result = await KudosRepoTest.SearchKudosSticker("great teamwork");

        //Assert
        Assert.That(result, Is.Not.Null);
        result.Should().HaveCount(1);
        result.Should().OnlyContain(k => k.Body.Contains("great teamwork", StringComparison.OrdinalIgnoreCase));
    }

    [Test]
    public async Task CreateKudosSticker_InsertsSingleRecordInDb()
    {
        //Arrange
        var giverId = "38788fd7-5c92-4875-8101-da4d7aa1f67c";
        var receiverId = "42752271-8e0a-4040-b496-e85285c93631";

        var newKudos = new KudosSticker
        {
            Body = "Integration test kudos",
            ReceiverId = receiverId,
            CompanyIDValue = 2,
            CreatedAt = DateTime.UtcNow
        };

        //Act
        var createKudosStickerTest = await KudosRepoTest.CreateKudosSticker(newKudos, giverId);

        //Assert
        createKudosStickerTest.Should().BeGreaterThan(0);

        var kudosSaved = await DbContext.KudosStickers.FirstOrDefaultAsync(kudo => kudo.KudosId == createKudosStickerTest);

        kudosSaved.Should().NotBeNull();
        kudosSaved.Body.Should().Be("Integration test kudos");
        kudosSaved.GiverId.Should().Be(giverId);
        kudosSaved.ReceiverId.Should().Be(receiverId);
        DbContext.KudosStickers.Remove(kudosSaved);
        await DbContext.SaveChangesAsync();
    }

    [Test]
    public async Task EditKudosSticker_UpdatesExistingKudos_WhenUserIsOwner()
    {
        //Arrange
        var giverId = "38788fd7-5c92-4875-8101-da4d7aa1f67c";
        var receiverId = "42752271-8e0a-4040-b496-e85285c93631";

        var originalKudos = new KudosSticker
        {
            Body = "Original kudos body Creation",
            ReceiverId = receiverId,
            CompanyIDValue = 2,
            CreatedAt = DateTime.UtcNow
        };

        var kudosStickerId = await KudosRepoTest.CreateKudosSticker(originalKudos, giverId);

        var kudosCreatedInDb = await KudosRepoTest.EditSingleKudosCardOwnerByUser(kudosStickerId, giverId);

        kudosCreatedInDb.Should().NotBeNull();

        var editedKudos = new KudosSticker
        {
            Body = "Edited kudos body",
            ReceiverId = receiverId,
            CompanyIDValue = 3
        };

        // Act
        var saveResult = await KudosRepoTest.SaveEditedKudosCard(kudosCreatedInDb!, editedKudos);
        // Assert
        saveResult.Should().BeTrue();

        var updatedKudos = await DbContext.KudosStickers.FirstOrDefaultAsync(k => k.KudosId == kudosStickerId);

        updatedKudos.Should().NotBeNull();
        updatedKudos!.Body.Should().Be("Edited kudos body");
        updatedKudos.CompanyIDValue.Should().Be(3);
        updatedKudos.GiverId.Should().Be(giverId);

        DbContext.KudosStickers.Remove(updatedKudos);
        await DbContext.SaveChangesAsync();
    }



    [Test]
    public async Task EditKudosSticker_ReturnsNull_WhenUserIsNotOwner()
    {
        // Arrange
        var ownerId = "38788fd7-5c92-4875-8101-da4d7aa1f67c";
        var nonOwnerId = "42752271-8e0a-4040-b496-e85285c93631";

        var originalKudos = new KudosSticker
        {
            Body = "Owner-only kudos",
            ReceiverId = nonOwnerId,
            CompanyIDValue = 2,
            CreatedAt = DateTime.UtcNow
        };

        var kudosId = await KudosRepoTest.CreateKudosSticker(originalKudos, ownerId);

        // Act
        var result = await KudosRepoTest.EditSingleKudosCardOwnerByUser(kudosId,nonOwnerId);

        // Assert
        result.Should().BeNull();

        var cleanup = await DbContext.KudosStickers.FindAsync(kudosId);
        DbContext.KudosStickers.Remove(cleanup!);
        await DbContext.SaveChangesAsync();
    }

}
