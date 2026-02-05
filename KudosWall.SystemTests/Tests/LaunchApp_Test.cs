using KudosWall.SystemTests.BlazerServerInfrastucture;
using KudosWall.SystemTests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace KudosWall.SystemTests.Tests;

[TestFixture]
public class LaunchApp_Test : SeleniumSetupBase
{
    [Test]
    public void CanLaunchBlazorServerApp()
    {

        var home = new HomePage(Driver);

        Assert.That(Driver.Url, Does.Contain("localhost"));

    }
}
