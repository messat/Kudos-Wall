using Kudos_Wall.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kudos_Wall.Data
{
    /// <summary>
    /// Jobs that run once when the app starts. Both are switched off unless a
    /// setting turns them on; the live demo turns them on in
    /// appsettings.Production.json so it can start from an empty database.
    /// </summary>
    public static class DatabaseStartup
    {
        public static async Task RunAsync(IServiceProvider services, IConfiguration configuration)
        {
            var migrateOnStartup = configuration.GetValue<bool>("Database:MigrateOnStartup");
            var demoEnabled = configuration.GetValue<bool>("Demo:Enabled");

            if (!migrateOnStartup && !demoEnabled)
            {
                return;
            }

            using var scope = services.CreateScope();

            if (migrateOnStartup)
            {
                // Builds the tables and sample kudos on an empty database,
                // and applies any new migrations after an update.
                var db = scope.ServiceProvider.GetRequiredService<AppKudosDbContext>();
                await db.Database.MigrateAsync();
            }

            if (demoEnabled)
            {
                var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                await EnsureDemoAccountAsync(users, configuration);
            }
        }

        // Makes sure the shared demo account exists and still has the password
        // shown on the login page.
        private static async Task EnsureDemoAccountAsync(UserManager<ApplicationUser> users, IConfiguration configuration)
        {
            var email = configuration["Demo:Email"];
            var password = configuration["Demo:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Demo:Enabled is on, but Demo:Email or Demo:Password is missing.");
            }

            var user = await users.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    Name = "Demo Visitor",
                    Role = "Visitor"
                };

                ThrowIfFailed(await users.CreateAsync(user, password), "create the demo account");
                return;
            }

            if (!await users.CheckPasswordAsync(user, password))
            {
                var token = await users.GeneratePasswordResetTokenAsync(user);
                ThrowIfFailed(await users.ResetPasswordAsync(user, token, password), "reset the demo account's password");
            }
        }

        private static void ThrowIfFailed(IdentityResult result, string action)
        {
            if (!result.Succeeded)
            {
                var reasons = string.Join(" ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Could not {action}: {reasons}");
            }
        }
    }
}
