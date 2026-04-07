using System.Security.Claims;

namespace Kudos_Wall.Services.Interfaces
{
    public interface IAuthService
    {
        //public string GetLoggedInUser();
        Task<ClaimsPrincipal> GetCurrentUser();
        string GetStaffGUID(ClaimsPrincipal user);
        Task<string> GetCurrentUserId();

    }
}
