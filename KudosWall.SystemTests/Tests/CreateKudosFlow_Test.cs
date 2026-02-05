using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KudosWall.SystemTests.BlazerServerInfrastucture;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace KudosWall.SystemTests.Tests
{
    [TestFixture]
    public class CreateKudosFlow_Test : SeleniumSetupBase
    {
        [Test]
        public void Login_AddKudos_AndAssertKudosVisibleOnHome()
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

            var email = "muhammad.essat@blacklightsoftware.com";
            var password = "Muhammad.essat@blacklightsoftware.com1";

          
            var kudosMessage = $"Selenium kudos Testing {DateTime.Now}";

           
            wait.Until(d => d.FindElement(By.Id("usernameInput"))).SendKeys(email);
            Driver.FindElement(By.Id("passwordInput")).SendKeys(password);

          
            Driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Thread.Sleep(2000);

          
            Driver.FindElement(By.LinkText("Add Kudos")).Click();

          
            wait.Until(d => d.FindElement(By.Id("messageInput")));

       
            Driver.FindElement(By.Id("messageInput")).SendKeys(kudosMessage);

            var assignedToSelect = new SelectElement(Driver.FindElement(By.Id("assignedTo")));
            assignedToSelect.SelectByIndex(9);

            var companyValueSelect = new SelectElement(Driver.FindElement(By.Id("companyValue")));
            companyValueSelect.SelectByIndex(2);

            Thread.Sleep(1000);
            Driver.FindElement(By.Id("giveKudosSubmitButton")).Click();

            wait.Until(d => d.Url.EndsWith("/"));

            wait.Until(d => d.PageSource.Contains(kudosMessage, StringComparison.OrdinalIgnoreCase));
            Thread.Sleep(5000);
            Assert.That(Driver.PageSource, Does.Contain(kudosMessage));

            Driver.FindElement(By.LinkText("Logout")).Click();

        
            wait.Until(d => d.FindElement(By.Id("logout-title")));

            Driver.FindElement(By.CssSelector("button.btn-logout")).Click();

            wait.Until(d => d.Url.Contains("/Identity/Account/Login", StringComparison.OrdinalIgnoreCase));

            var loginHeading = wait.Until(d => d.FindElement(By.CssSelector("p.login-heading")));
            Assert.That(loginHeading.Text, Is.EqualTo("Kudos Wall Log In"));

            Thread.Sleep(5000);

        }


    }
}
