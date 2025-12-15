using Kudos_Wall.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Kudos_Wall.Services
{
    public class AuthService : IAuthService
    {
        public AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

        public AuthService(AuthenticationStateProvider authStateProvider)
        {
            AuthenticationStateProvider = authStateProvider;
        }
        public async void GetLoggedInUser()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();

            var user = authState.User;
            var currentStaffId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";
            throw new NotImplementedException();
        }
    }
}
