using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Kudos_Wall.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Kudos_Wall.Repositories
{
    public class KudosRepository : IKudosRepository
    {
        private readonly AppKudosDbContext _context;
        public KudosRepository(AppKudosDbContext context)
        {
            _context = context;
        }

        public async Task<List<KudosSticker>> GetAllKudosStickers()
        {
            return await _context.KudosStickers.Include(s => s.Giver).Include(r => r.Receiver).Include(k => k.CompanyVal).Include(c => c.ReactionKudos).OrderByDescending(k => k.CreatedAt).ToListAsync();
        }

        public async Task<List<KudosSticker>> GetFilteredKudosStickers(string? fromUserId, string? toUserId, int? companyValueID, DateTime? dateFrom, DateTime? dateTo)
        {
            var filterQuery = _context.KudosStickers
                    .Include(k => k.Giver)
                    .Include(k => k.Receiver)
                    .Include(k => k.CompanyVal)
                    .Include(k => k.ReactionKudos)
                    .AsQueryable();

            if (!string.IsNullOrWhiteSpace(fromUserId))
            {
                filterQuery = filterQuery.Where(k => k.GiverId == fromUserId);
            }

            if (!string.IsNullOrWhiteSpace(toUserId))
            {
                filterQuery = filterQuery.Where(k => k.ReceiverId == toUserId);
            }

            if (companyValueID.HasValue)
            {
                filterQuery = filterQuery.Where(k => k.CompanyIDValue == companyValueID.Value);
            }

            if (dateFrom.HasValue)
            {
                filterQuery = filterQuery.Where(k => k.CreatedAt >= dateFrom.Value.Date);
            }

            if (dateTo.HasValue)
            {
                var endExclusive = dateTo.Value.Date.AddDays(1);
                filterQuery = filterQuery.Where(k => k.CreatedAt < endExclusive);
            }

            return await filterQuery.OrderByDescending(k => k.CreatedAt).ToListAsync();
        }

        public async Task<List<KudosSticker>> GetFilteredOptions(string optionsSelector, string currentStaffId)
        {
            var query = _context.KudosStickers
                         .Include(k => k.Giver)
                         .Include(k => k.Receiver)
                         .Include(k => k.CompanyVal)
                         .Include(k => k.ReactionKudos)
                         .AsQueryable();

            if (optionsSelector == "1")
            {
                return await query.OrderBy(k => k.CreatedAt).ToListAsync();
            }
            else if (optionsSelector == "2")
            {
                return await query.OrderByDescending(k => k.CreatedAt).ToListAsync();
            }
            else if (optionsSelector == "3")
            {
                var topGiverOrder = await query.ToListAsync();
                return topGiverOrder.GroupBy(k => k.GiverId).OrderByDescending(g => g.Count()).SelectMany(g => g).ToList();
            }
            else if (optionsSelector == "4")
            {
                var topReceiverOrder = await query.ToListAsync();
                return topReceiverOrder.GroupBy(k => k.ReceiverId).OrderByDescending(g => g.Count()).SelectMany(g => g).ToList();
            }
            else if (optionsSelector == "5")
            {
                return await query.Where(k => k.GiverId == currentStaffId).ToListAsync();
            }
            else if (optionsSelector == "6")
            {
                return await query.Where(k => k.ReceiverId == currentStaffId).ToListAsync();
            }
            else
            {
                return await GetAllKudosStickers();
            }

        }

        public async Task<List<KudosSticker>> SearchKudosSticker(string searchTerm)
        {
            // Split search term into words
            var words = searchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var query = _context.KudosStickers
                        .Include(k => k.Giver)
                        .Include(k => k.Receiver)
                        .Include(k => k.CompanyVal)
                        .Include(k => k.ReactionKudos)
                        .AsQueryable();
            // Require all words to be present in the Body (case-insensitive)
            foreach (var word in words)
            {
                var temp = word; // Prevent modified closure issue
                query = query.Where(k => k.Body.Contains(temp));
            }

            return await query.OrderByDescending(k => k.CreatedAt).ToListAsync();
        }

        public async Task<bool> AddLikeToKudos(int kudosId, string currentStaffId)
        {
            var kudos = await _context.KudosStickers.FindAsync(kudosId);
            if (kudos == null || kudos.GiverId == currentStaffId)
            {
                return false;
            }

            var alreadyLiked = await _context.ReactionKudos.AnyAsync(r => r.KudosIdPost == kudosId && r.StaffIdPostedOnKudos == currentStaffId);
            if (alreadyLiked)
            {
                return false;
            }

            var reaction = new ReactionKudo
            {
                KudosIdPost = kudosId,
                StaffIdPostedOnKudos = currentStaffId,
                LikesCounter = 1
            };

            _context.ReactionKudos.Add(reaction);
            await _context.SaveChangesAsync();
            return true;

            }

        public async Task<bool> DeleteSingleKudos(int kudosId)
        {
            var kudos = await _context.KudosStickers.Include(k => k.ReactionKudos).FirstOrDefaultAsync(k => k.KudosId == kudosId);
            if (kudos == null)
            {
                return false;
            }
            if(kudos != null)
            {

            if (kudos.ReactionKudos != null && kudos.ReactionKudos.Any())
            {
                _context.ReactionKudos.RemoveRange(kudos.ReactionKudos);
            }
            }

            _context.KudosStickers.Remove(kudos);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CreateKudosSticker(KudosSticker kudos, string giverId)
        {
            kudos.GiverId = giverId;
            _context.KudosStickers.Add(kudos);
            await _context.SaveChangesAsync();
            return kudos.KudosId;
        }

        public async Task<KudosSticker?> EditSingleKudosCardOwnerByUser(int kudosCardId, string? currentUserId)
        {
            return await _context.KudosStickers.Include(k => k.Giver).Include(k => k.Receiver).Include(k => k.CompanyVal).FirstOrDefaultAsync(k => k.KudosId == kudosCardId && k.GiverId == currentUserId);
        }

        public async Task<KudosSticker?> GetSingleKudosByIdAndUserOwner(int kudosCardId, string? currentUserId)
        {
            return await _context.KudosStickers.FirstOrDefaultAsync(k => k.KudosId == kudosCardId && k.GiverId == currentUserId);
        }

        public async Task<bool> SaveEditedKudosCard(KudosSticker kudos, KudosSticker kudosCardToEdit)
        {
            kudos.Body = kudosCardToEdit.Body;
            kudos.ReceiverId = kudosCardToEdit.ReceiverId;
            kudos.CompanyIDValue = kudosCardToEdit.CompanyIDValue;
            await _context.SaveChangesAsync();
            return true;
        }



    }
    }
