using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Kudos_Wall.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Kudos_Wall.Pages
{
    public partial class Index : ComponentBase
    {
        [Inject]
        public AppKudosDbContext? Context { get; set; }

        [Inject]
        public AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

        //[Inject]
        //public IAuthService AuthService { get; set; } = null!;

        [Inject]
        public IJSRuntime JS { get; set; } = null!;

        public string currentUserName { get; set; } = "";
        public string currentUserAvatar { get; set; } = "";
        public string currentStaffId { get; set; } = null!;
        public List<KudosSticker> KudosList { get; set; } = new();

        public string optionSelector { get; set; } = "0";

        public bool noSearchFound = false;

        public ReactionKudo ReactionKudosUser = null!;

        private int? _pendingDeleteKudosId;
        private readonly string fullTitle = "Welcome to the Kudos Wall";
        private string typedTitle = "";
        private CancellationTokenSource? _cancelToken;

        public sealed record UserOption(string Id, string Name);

        public List<UserOption> UserOptions {  get; set; } = new();
        public string? SelectedFromUserId { get; set; } = "";
        public string? SelectedToUserId { get; set; } = null!;

        public List<CompanyValue> CompanyValueOptions { get; set; } = new();
        public int? SelectCompanyValueId { get; set; } = null!;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }


        protected override async Task OnInitializedAsync()
        {
            //AuthService.GetLoggedInUser();

        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            currentStaffId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "";

            if (!string.IsNullOrWhiteSpace(currentStaffId))
            {
                var userSignedIn = await Context.Users.Where(u => u.Id == currentStaffId).Select(k => new { k.Name, k.Avatar }).FirstOrDefaultAsync();
                currentUserName = userSignedIn?.Name ?? user.Identity?.Name ?? "";
                currentUserAvatar = userSignedIn?.Avatar ?? "";
            }

            //Get all Blacklight Users from ASPNET users table
            UserOptions = await Context.Users.OrderBy(s => s.Name ?? s.UserName).Select(u => new UserOption(u.Id, u.Name)).ToListAsync();

            //Gets all company values from companyval entity
            CompanyValueOptions = await Context.CompanyValues.OrderBy(cv => cv.Name).ToListAsync();
            await ApplyFiltersAsync();
            
            KudosList = await Context.KudosStickers.Include(s => s.Giver).Include(r => r.Receiver).Include(k => k.CompanyVal).Include(c => c.ReactionKudos).OrderByDescending(k => k.CreatedAt).ToListAsync();

            _cancelToken = new CancellationTokenSource();
            await TypedTitle(_cancelToken.Token);
        }

        private async Task TypedTitle(CancellationToken token)
        {
            typedTitle = "";

            foreach(var chr in fullTitle)
            {
                if (token.IsCancellationRequested)
                {
                    return;
                }

                typedTitle += chr;

                //make blazer re-render
                await InvokeAsync(StateHasChanged);

                await Task.Delay(60, token);
            }
        }

        public void Dispose()
        {
            _cancelToken?.Cancel();
            _cancelToken?.Dispose();
        }

        //This is the query that applies the filtered query search. 
        public async Task ApplyFiltersAsync()
        {
            var filterQuery = Context.KudosStickers
                    .Include(k => k.Giver)
                    .Include(k => k.Receiver)
                    .Include(k => k.CompanyVal)
                    .Include(k => k.ReactionKudos)
                    .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SelectedFromUserId))
            {
                filterQuery = filterQuery.Where(k => k.GiverId == SelectedFromUserId);
            }

            if (!string.IsNullOrWhiteSpace(SelectedToUserId))
            {
                filterQuery = filterQuery.Where(k => k.ReceiverId == SelectedToUserId);
            }

            if (SelectCompanyValueId.HasValue)
            {
                filterQuery = filterQuery.Where(k => k.CompanyIDValue == SelectCompanyValueId);
            }

            if (DateFrom.HasValue)
            {
                filterQuery = filterQuery.Where(k => k.CreatedAt >= DateFrom.Value.Date);
            }

            if (DateTo.HasValue)
            {
                var endExclusive = DateTo.Value.Date.AddDays(1);
                filterQuery = filterQuery.Where(k => k.CreatedAt < endExclusive);
            }

            KudosList = await filterQuery.OrderByDescending(k => k.CreatedAt).ToListAsync();

        }



        public async Task FilterOptions()
        {
            noSearchFound = false;   
            var allKudos = await Context.KudosStickers.Include(s => s.Giver).Include(r => r.Receiver).Include(k => k.CompanyVal).OrderByDescending(k => k.CreatedAt).ToListAsync();

            if (optionSelector == "1")
            {
                KudosList = allKudos.OrderBy(k => k.CreatedAt).ToList();

            }
            else if (optionSelector == "2")
            {
                KudosList = allKudos.OrderByDescending(k => k.CreatedAt).ToList();
            }
            else if (optionSelector == "3")
            {
                KudosList = allKudos.GroupBy(k => k.GiverId).OrderByDescending(g => g.Count()).SelectMany(g => g.Select(k => k)).ToList();
            } 
            else if (optionSelector == "4")
            {
                KudosList = allKudos.GroupBy(k => k.ReceiverId).OrderByDescending(g => g.Count()).SelectMany(g => g).ToList();
            }
            else if (optionSelector == "5")
            {
                KudosList = allKudos.Where(k => k.GiverId == currentStaffId).ToList();
            }
            else if (optionSelector == "6")
            {
                KudosList = allKudos.Where(k => k.ReceiverId == currentStaffId).ToList();
            }
            else
            {
                KudosList = allKudos;
            }
        }

        [Parameter]
        public string? SearchTerm { get; set; }
        public async Task SearchKudos()
        {
            if (string.IsNullOrWhiteSpace(SearchTerm))
            {
                KudosList = await Context.KudosStickers.OrderByDescending(k => k.CreatedAt).ToListAsync();
                noSearchFound = false;
                return;
            }

            // Only allow search if input is letters, numbers, and spaces
            if (!System.Text.RegularExpressions.Regex.IsMatch(SearchTerm, @"^[A-Za-z0-9 ]+$"))
            {
                KudosList = new List<KudosSticker>();
                noSearchFound = true;
                return;
            }

            // Split search term into words
            var words = SearchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var query = Context.KudosStickers.AsQueryable();

            // Require all words to be present in the Body (case-insensitive)
            foreach (var word in words)
            {
                var temp = word; // Prevent modified closure issue
                query = query.Where(k => k.Body.Contains(temp));
            }

            KudosList = await query.ToListAsync();
            noSearchFound = KudosList.Count == 0;
         
        }

        public async Task LikeKudosCounter(int kudosId)
        {
            var kudos = await Context.KudosStickers.FindAsync(kudosId);
            if (kudos == null || kudos.GiverId == currentStaffId)
            {
                return;
            }

            var alreadyLiked = await Context.ReactionKudos
                .AnyAsync(r => r.KudosIdPost == kudosId && r.StaffIdPostedOnKudos == currentStaffId);

            if (alreadyLiked)
            {
                return;
            }
           
            var reaction = new ReactionKudo
            {
                KudosIdPost = kudosId,
                StaffIdPostedOnKudos = currentStaffId,
                LikesCounter = 1
            };
            Context.ReactionKudos.Add(reaction);
            await Context.SaveChangesAsync();
            

            KudosList = await Context.KudosStickers
                .Include(s => s.Giver)
                .Include(r => r.Receiver)
                .Include(k => k.CompanyVal)
                .Include(c => c.ReactionKudos)
                .OrderByDescending(k => k.CreatedAt)
                .ToListAsync();

        }

        public async Task DeleteKudos(int kudosId)
        {
            var kudos = await Context.KudosStickers
                    .Include(k => k.ReactionKudos)
                    .FirstOrDefaultAsync(k => k.KudosId == kudosId);

            if (kudos != null)
            {

                if (kudos.ReactionKudos != null && kudos.ReactionKudos.Any())
                {
                    Context.ReactionKudos.RemoveRange(kudos.ReactionKudos);
                }

                Context.KudosStickers.Remove(kudos);
                await Context.SaveChangesAsync();

                KudosList = await Context.KudosStickers
                    .Include(s => s.Giver)
                    .Include(r => r.Receiver)
                    .Include(k => k.CompanyVal)
                    .Include(c => c.ReactionKudos)
                    .OrderByDescending(k => k.CreatedAt)
                    .ToListAsync();
            }
        }


        public async Task OpenDeleteModal(int kudosId)
        {
            _pendingDeleteKudosId = kudosId;
            await JS.InvokeVoidAsync("bootstrapModal.show", "deleteKudosModal");
        }

        public async Task ConfirmDeleteKudos()
        {
            if(_pendingDeleteKudosId == null)
            {
                return;
            }
            await DeleteKudos(_pendingDeleteKudosId.Value); 

            await JS.InvokeVoidAsync("bootstrapModal.hide", "deleteKudosModal");
            _pendingDeleteKudosId = null;
        }

    }
}
