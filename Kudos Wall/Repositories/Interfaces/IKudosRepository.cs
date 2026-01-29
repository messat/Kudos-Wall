using Kudos_Wall.Models;

namespace Kudos_Wall.Repositories.Interfaces
{
    public interface IKudosRepository
    {
        Task<List<KudosSticker>> GetAllKudosStickers();
        Task<List<KudosSticker>> GetFilteredKudosStickers(string? fromUserId, string? toUserId, int? companyValueID, DateTime? dateFrom, DateTime? dateTo);
        Task<List<KudosSticker>> GetFilteredOptions(string optionsSelector, string currentStaffId);
        Task<List<KudosSticker>> SearchKudosSticker(string searchTerm);

        Task<bool> AddLikeToKudos(int kudosId, string currentStaffId);
        Task<bool> DeleteSingleKudos(int kudosId);
        Task<int> CreateKudosSticker(KudosSticker kudos, string giverId);
    }
}
