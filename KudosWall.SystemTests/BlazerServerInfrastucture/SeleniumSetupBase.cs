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
        private static readonly string BlazorProjectPath = FindBlazorProjectPath();

        // Walks up from the test output folder to the solution file,
        // so the tests run from wherever the repo is cloned.
        private static string FindBlazorProjectPath()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);

            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Kudos Wall.sln")))
            {
                directory = directory.Parent;
            }

            if (directory == null)
            {
                throw new FileNotFoundException("Could not find 'Kudos Wall.sln' above the test output folder.");
            }

            return Path.Combine(directory.FullName, "Kudos Wall", "Kudos Wall.csproj");
        }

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