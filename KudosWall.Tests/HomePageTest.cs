using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bunit;
using Bunit.TestDoubles;
using NUnit.Framework;
using Kudos_Wall.Pages;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Kudos_Wall.Data;
using Microsoft.Extensions.Configuration;

namespace KudosWall.Tests
{

    public class HomePageTest
    {
        [Test]
        public void IndexPageRenderAuthenticatedUser()
        {
            using var ctx = new Bunit.TestContext();

            // Load configuration from appsettings.json
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            ctx.Services.AddSingleton<IConfiguration>(config);

            // Register AppKudosDbContext with real connection string
            ctx.Services.AddDbContext<AppKudosDbContext>();

            var authContext = ctx.AddTestAuthorization();
            authContext.SetAuthorized("TestUser1");
            authContext.SetClaims(
                new Claim(ClaimTypes.Name, "Muhammad E"),
                new Claim(ClaimTypes.Email,"muhammad@blacklightsoftware.com")
            );

            var cut = ctx.RenderComponent<Kudos_Wall.Pages.Index>();

            // Wait for the component to render dynamic content
            cut.WaitForAssertion(() =>
            {
                // Find the first h5.card-title and assert its content
                var h5 = cut.Find("h5.card-title");
                h5.MarkupMatches(@"<h5 class=""card-title"">
            <strong style=""text-decoration: underline"">To</strong>
            Muhammad Essat
            <img src=""https://img.favpng.com/24/5/11/microsoft-logo-information-png-favpng-mNUNNAn4AsQ14GFF26KY80pBh.jpg"" class=""avatar avatar-36 bg-light rounded-circle text-white p-1"" > 
                </h5>");
            }, TimeSpan.FromSeconds(5));
        }
    }
}
