using KudosWall.SystemTests.BlazerServerInfrastucture;
using KudosWall.SystemTests.Pages;

namespace KudosWall.SystemTests;

[TestFixture]
public class Login_Test : SeleniumSetupBase
{
    [Test]
    public void CanLogin()
    {
        var loginPage = new LoginPage(Driver);

        loginPage.Login(
            "muhammad.essat@blacklightsoftware.com",
            "Muhammad.essat@blacklightsoftware.com1"
        );

        Thread.Sleep(20000); // temp: just to see it navigate
        Assert.That(Driver.Url, Does.Not.Contain("/Identity/Account/Login"));
        Assert.That(Driver.Url, Does.Contain("https://localhost:7066/"));
    }
}
