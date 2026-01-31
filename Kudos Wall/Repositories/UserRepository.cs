using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Kudos_Wall.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using static Kudos_Wall.Pages.Index;

namespace Kudos_Wall.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppKudosDbContext _context = null!;

        public UserRepository(AppKudosDbContext context)
        {
            _context = context;
        }
        public async Task<(string? Name, string? Avatar)> GetNameAndAvatarUserSignedIn(string userId)
        {
            var user = await _context.Users.Where(u => u.Id == userId).Select(k => new { k.Name, k.Avatar }).FirstOrDefaultAsync();
            return (user?.Name, user?.Avatar);
        }

        public async Task<List<(string Id, string Name)>> GetAllUserOptions()
        {
            return await _context.Users.OrderBy(s => s.Name ?? s.UserName).Select(u => new ValueTuple<string, string>(u.Id, u.Name)).ToListAsync();
        }

        public async Task<List<ApplicationUser>> GetAllStaffListExcludingUser(string currentUserId)
        {
            return await _context.Users.Where(u => u.Id != currentUserId).OrderBy(n => n.Name).ToListAsync();
        }
    }
}
