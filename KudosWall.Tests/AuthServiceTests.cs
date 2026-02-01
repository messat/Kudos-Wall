using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Moq;
using NUnit.Framework;
using Kudos_Wall.Services;
using Kudos_Wall.Services.Interfaces;

namespace KudosWall.Tests
{
    [TestFixture]
    public class AuthServiceTests
    {
        private Mock<AuthenticationStateProvider> authenticationStateProviderMock = null!;

        // Mocking AuthService that is under testing
        private IAuthService authServiceUnderTest = null!;

        [SetUp]
        public void SetUp()
        {
            authenticationStateProviderMock = new Mock<AuthenticationStateProvider>(MockBehavior.Strict);

            // Inject mock provider into AuthService
            authServiceUnderTest = new AuthService(authenticationStateProviderMock.Object);
        }


        [Test]
        public async Task GetCurrentUser_ReturnsUserFromAuthenticationStateProvider()
        {
            // Arrange
            var expectedUser = CreateClaimsPrincipalWithUserId("staff-689");

            authenticationStateProviderMock.Setup(provider => provider.GetAuthenticationStateAsync()).ReturnsAsync(new AuthenticationState(expectedUser));

            // Act
            var actualUser = await authServiceUnderTest.GetCurrentUser();

            // Assert
            Assert.That(actualUser, Is.Not.Null);
            Assert.That(actualUser.Identity?.IsAuthenticated, Is.True);
            Assert.That(actualUser.Identity.Name, Is.EqualTo("Muhammad Essat"));
            Assert.That(actualUser.FindFirst(ClaimTypes.NameIdentifier)?.Value, Is.EqualTo("staff-689"));

            authenticationStateProviderMock.Verify(provider => provider.GetAuthenticationStateAsync(), Times.Once);
        }


        [Test]
        public void GetStaffGUID_ReturnsNameIdentifierClaimValue()
        {
            // Arrange
            var expectedStaffId = "42752271-8e0a-4040-b496-e85285c93631";
            var userWithId = CreateClaimsPrincipalWithUserId(expectedStaffId);

            // Act
            var actualStaffId = authServiceUnderTest.GetStaffGUID(userWithId);

            // Assert
            Assert.That(actualStaffId, Is.EqualTo(expectedStaffId));
        }

        [Test]
        public void GetStaffGUID_ReturnsEmptyStringWhenNameIdentifierClaimMissing()
        {
            // Arrange
            var userWithoutId = CreateClaimsPrincipalWithoutUserId();

            // Act
            var actualStaffId = authServiceUnderTest.GetStaffGUID(userWithoutId);

            // Assert
            Assert.That(actualStaffId, Is.EqualTo(""));
            authenticationStateProviderMock.Verify(provider => provider.GetAuthenticationStateAsync(), Times.Never);
        }

        [Test]
        public async Task GetCurrentUserId_ReturnsNameIdentifierClaimValue()
        {
            // Arrange
            var expectedUserId = "staff-9876584";
            var userWithId = CreateClaimsPrincipalWithUserId(expectedUserId);

            authenticationStateProviderMock.Setup(provider => provider.GetAuthenticationStateAsync()).ReturnsAsync(new AuthenticationState(userWithId));

            // Act
            var actualUserId = await authServiceUnderTest.GetCurrentUserId();

            // Assert
            Assert.That(actualUserId, Is.EqualTo(expectedUserId));

            authenticationStateProviderMock.Verify(provider => provider.GetAuthenticationStateAsync(),Times.Once);
        }

        
        private static ClaimsPrincipal CreateClaimsPrincipalWithUserId(string userId)
        {
            // Identity represents a logged-in user in ASP.NET
            var identity = new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId),
                    new Claim(ClaimTypes.Name, "Muhammad Essat")
                },
                authenticationType: "UnitTestAuth"
            );

            return new ClaimsPrincipal(identity);
        }

        private static ClaimsPrincipal CreateClaimsPrincipalWithoutUserId()
        {
            var identity = new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.Name, "Muhammad Essat")
                },
                authenticationType: "UnitTestAuth"
            );

            return new ClaimsPrincipal(identity);
        }
    }
}
