using NUnit.Framework;
using OpenQA.Selenium;

namespace KudosWall.SystemTests.BlazerServerInfrastucture
{
    public abstract class SeleniumSetupBase
    {
        protected IWebDriver Driver = null!;
        protected BlazorServerLauncher KudosWallApp = null!;
        protected string BaseUrl = null!;

        private const int Port = 7066;
        private static readonly string BlazorProjectPath = @"C:\Users\user\Downloads\SpikingSQLiteBlazer\Kudos Wall\Kudos Wall\Kudos Wall.csproj";

        [SetUp]
        public void Setup()
        {
            KudosWallApp = new BlazorServerLauncher(BlazorProjectPath, Port);
            KudosWallApp.WaitUntilReady(TimeSpan.FromSeconds(30));

            BaseUrl = KudosWallApp.BaseUrl;

            Driver = WebDriverFactory.CreateChromeDriver();
            Driver.Navigate().GoToUrl(BaseUrl);
        }

        [TearDown]
        public void Teardown()
        {
            try { Driver?.Quit(); } catch { }
            try { Driver?.Dispose(); } catch { }
            try { KudosWallApp?.Dispose(); } catch { }
        }
    }
}