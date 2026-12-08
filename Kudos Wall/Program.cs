using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Kudos_Wall.Repositories;
using Kudos_Wall.Repositories.Interfaces;
using Kudos_Wall.Services;
using Kudos_Wall.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kudos_Wall
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Shared hosting has no Windows user profile to keep the sign-in keys in,
            // so everyone would be signed out on every restart. A folder set in
            // settings keeps the keys between restarts.
            var keysFolder = builder.Configuration["DataProtection:KeysFolder"];
            if (!string.IsNullOrWhiteSpace(keysFolder))
            {
                builder.Services.AddDataProtection()
                    .SetApplicationName("KudosWall")
                    .PersistKeysToFileSystem(new DirectoryInfo(Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, keysFolder))));
            }

            var connectionString = builder.Configuration.GetConnectionString("KudosDb")
                ?? throw new InvalidOperationException("Connection for Kudos Db not found.");

            builder.Services.AddRazorPages(options =>
            {
                options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Login");
                options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Register");
                //options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/AccessDenied");
                //options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/ForgotPassword");
                //options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/ResetPassword");
            });
            builder.Services.AddServerSideBlazor();

            builder.Services.AddDbContext<AppKudosDbContext>(options =>
                options.UseSqlServer(connectionString));

            //builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<AppKudosDbContext>();

            //builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<AppKudosDbContext>();

            // Force auth everywhere; Identity UI pages have [AllowAnonymous]
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IKudosRepository, KudosRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ICompanyValueRepository, CompanyValueRepository>();

            builder.Services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
            {
                o.Password.RequiredLength = 12;
                o.Password.RequireNonAlphanumeric = true;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppKudosDbContext>()
            .AddDefaultTokenProviders()
            .AddDefaultUI();

            builder.Services.ConfigureApplicationCookie(o =>
            {
                o.LoginPath = "/Identity/Account/Login";
                o.AccessDeniedPath = "/Identity/Account/AccessDenied";
                o.ExpireTimeSpan = TimeSpan.FromHours(8);
                o.SlidingExpiration = true;
                o.Cookie.HttpOnly = true;
                o.Cookie.SameSite = SameSiteMode.Lax;
                o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });


            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorPages();      // Identity UI
            app.MapBlazorHub();
            app.MapFallbackToPage("/_Host");

            await DatabaseStartup.RunAsync(app.Services, app.Configuration);

            await app.RunAsync();
        }
    }
}
