using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Kudos_Wall.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Kudos_Wall.Repositories
{
    public class CompanyValueRepository : ICompanyValueRepository
    {
        private readonly AppKudosDbContext _context;

        public CompanyValueRepository(AppKudosDbContext context)
        {
            _context = context;
        }

        public async Task<List<CompanyValue>> GetAllCompanyValues()
        {
            return await _context.CompanyValues.OrderBy(cv => cv.Name).ToListAsync();
        }
    }
}
