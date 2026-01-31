using Kudos_Wall.Models;

namespace Kudos_Wall.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<(string? Name, string? Avatar)> GetNameAndAvatarUserSignedIn(string userId);
        Task<List<(string Id, string Name)>> GetAllUserOptions();
        Task<List<ApplicationUser>> GetAllStaffListExcludingUser(string currentUserId);
    }
}
