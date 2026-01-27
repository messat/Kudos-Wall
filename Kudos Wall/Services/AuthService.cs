using Kudos_Wall.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace Kudos_Wall.Services
{
    public class AuthService : IAuthService
    {

        public AuthenticationStateProvider _authenticationProvider { get; set; }

        public AuthService(AuthenticationStateProvider authenticationStateProvider)
        {
            _authenticationProvider = authenticationStateProvider;
        }
        public async Task<ClaimsPrincipal> GetCurrentUser()
        {
            var authState = await _authenticationProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            return user;
            //throw new NotImplementedException();
        }
        public string GetStaffGUID(ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        }

        public async Task<string> GetCurrentUserId()
        {
            var user = await GetCurrentUser();
            return GetStaffGUID(user);
        }
    }
}
