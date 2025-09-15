using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Bunit;
using NUnit;
using KudosWall;
using NUnit.Framework;
//using Kudos_Wall.Pages;
using Kudos_Wall.Shared;
using Kudos_Wall.Areas.Identity.Pages.Account;
using Kudos_Wall;


namespace KudosWall.Tests
{
    public class BlazorTesting
    {
        private WebApplicationFactory<Program> appFactory;
        private HttpClient client;

        [SetUp]
        public void SetUp()
        {
            appFactory = new WebApplicationFactory<Program>();
            client = appFactory.CreateClient();
        }
        [Test]
        public async Task LoginComponentIdenityRender()
        {
            var response = await client.GetAsync("/Identity/Account/Login");
            var html = await response.Content.ReadAsStringAsync();

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.IsTrue(html.Contains("<form")); 
            Assert.IsTrue(html.Contains("type=\"email\"")); 
            Assert.IsTrue(html.Contains("type=\"password\""));
            Assert.IsTrue(html.Contains("<button type=\"submit\" class=\"btn btn-lg login-btn\">Log In Kudos Wall</button>"));
        }

        public async Task LogOutComponentIdentityRender()
        {
            var response = await client.GetAsync("/Identity/Account/Logout");
            var html = await response.Content.ReadAsStringAsync();

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.IsTrue(response.StatusCode == HttpStatusCode.Redirect);
           
        }



        [TearDown]
        public void TearDown() { 
            client.Dispose();
            appFactory.Dispose(); 
        }

    }
}
