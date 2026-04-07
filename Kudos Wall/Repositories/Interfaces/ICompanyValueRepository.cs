using Kudos_Wall.Models;

namespace Kudos_Wall.Repositories.Interfaces
{
    public interface ICompanyValueRepository
    {
        Task<List<CompanyValue>> GetAllCompanyValues();
    }
}
