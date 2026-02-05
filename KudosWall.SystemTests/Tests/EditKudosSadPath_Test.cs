using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using KudosWall.SystemTests.BlazerServerInfrastucture;

namespace KudosWall.SystemTests.Tests
{
    [TestFixture]
    public class EditKudosSadPath_Test : SeleniumSetupBase
    {
        [Test]
        public void Login_ClickFirstEdit_ThenNavigateToEdit1_ShowsAccessDenied()
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

            var email = "muhammad.essat@blacklightsoftware.com";
            var password = "Muhammad.essat@blacklightsoftware.com1";

            wait.Until(d => d.FindElement(By.Id("usernameInput"))).SendKeys(email);
            Driver.FindElement(By.Id("passwordInput")).SendKeys(password);
            Driver.FindElement(By.CssSelector("button[type='submit']")).Click();
           
            wait.Until(d => !d.Url.Contains("/Identity/Account/Login", StringComparison.OrdinalIgnoreCase));

            Driver.Navigate().GoToUrl($"{BaseUrl}kudos/edit/1");

            var alert = wait.Until(d => d.FindElement(By.CssSelector("div.alert.alert-danger[role='alert']")));
            Thread.Sleep(5000);
            Assert.That(alert.Text, Does.Contain("Access Denied").IgnoreCase);
            Assert.That(alert.Text, Does.Contain("You can only").IgnoreCase);
            Assert.That(alert.Text, Does.Contain("edit kudos you created").IgnoreCase);

            
        }
    }
}
