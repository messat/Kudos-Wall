using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KudosWall.SystemTests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;


        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void Login(string email, string password)
        {
            _driver.FindElement(By.Id("usernameInput")).SendKeys(email);
            _driver.FindElement(By.Id("passwordInput")).SendKeys(password);

            // Button has no id, so select by type=submit
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
        }



    }
}
