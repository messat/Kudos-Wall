using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Kudos_Wall.Repositories.Interfaces;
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
        public IAuthService AuthService { get; set; } = null!;
        [Inject]
        public IUserRepository UserRepo { get; set; } = null!;
        [Inject]
        public ICompanyValueRepository CompanyValueRepo { get; set; } = null!;

        [Inject]
        public IKudosRepository KudosRepo { get; set; } = null!;

        [Inject]
        public IJSRuntime JS { get; set; } = null!;

        public string currentUserName { get; set; } = "";
        public string currentUserAvatar { get; set; } = "";
        public string CurrentStaffId { get; set; } = null!;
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
        public string? SelectedFromUserId { get; set; } = null!;
        public string? SelectedToUserId { get; set; } = null!;

        public List<CompanyValue> CompanyValueOptions { get; set; } = new();
        public int? SelectCompanyValueId { get; set; } = null!;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        public bool isSpinning;

        public string? DateRangeError { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var user = await AuthService.GetCurrentUser();
            CurrentStaffId = AuthService.GetStaffGUID(user);

            if (!string.IsNullOrWhiteSpace(CurrentStaffId))
            {
                var (name, avatar) = await UserRepo.GetNameAndAvatarUserSignedIn(CurrentStaffId);
                currentUserName = name ?? user.Identity?.Name ?? "";
                currentUserAvatar = avatar ?? "";
            }

            var userOptions = await UserRepo.GetAllUserOptions();
            UserOptions = userOptions.Select(o => new UserOption(o.Id, o.Name)).ToList();

            CompanyValueOptions = await CompanyValueRepo.GetAllCompanyValues();
            //await ApplyFiltersAsync();

            KudosList = await KudosRepo.GetAllKudosStickers();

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
            var today = DateTime.Today;
            if (DateFrom.HasValue && DateFrom.Value.Date > today)
            {
                DateFrom = today;
            }
            if(DateTo.HasValue && DateTo.Value.Date > today)
            {
                DateTo = today;
            }

            if(DateFrom.HasValue && DateTo.HasValue && (DateFrom.Value > DateTo.Value))
            {
                DateRangeError = "Date To cannot be earlier than Date From.";
                return;
            }
            DateRangeError = null;
            KudosList = await KudosRepo.GetFilteredKudosStickers(SelectedFromUserId, SelectedToUserId, SelectCompanyValueId, DateFrom, DateTo);
        }





        public async Task FilterOptions()
        {
            noSearchFound = false;
            var allKudos = await KudosRepo.GetAllKudosStickers();

            KudosList = await KudosRepo.GetFilteredOptions(optionSelector, CurrentStaffId);

        }

        [Parameter]
        public string? SearchTerm { get; set; }
        public async Task SearchKudos()
        {
            if (string.IsNullOrWhiteSpace(SearchTerm))
            {
                KudosList = await KudosRepo.GetAllKudosStickers();
                noSearchFound = false;
                return;
            }

            // Only allow search if input is letters, numbers, and spaces
            if (!System.Text.RegularExpressions.Regex.IsMatch(SearchTerm, @"^[A-Za-z0-9 \-]+$"))
            {
                KudosList = new List<KudosSticker>();
                noSearchFound = true;
                return;
            }

            KudosList = await KudosRepo.SearchKudosSticker(SearchTerm);
            noSearchFound = KudosList.Count == 0;
        }

        private async Task ResetFiltersAndReload()
        {
            isSpinning = true;

            optionSelector = "0";
            SelectedFromUserId = "";
            SelectedToUserId = "";
            SelectCompanyValueId = null;
            DateFrom = null;
            DateTo = null;

            KudosList = await KudosRepo.GetAllKudosStickers();

            await Task.Delay(250);
            isSpinning = false;
        }

        public async Task LikeKudosCounter(int kudosId)
        {
            bool likedKudos = await KudosRepo.AddLikeToKudos(kudosId, CurrentStaffId);
            if (!likedKudos)
            {
                return;
            }

            KudosList = await KudosRepo.GetAllKudosStickers();
        }

        public async Task DeleteKudos(int kudosId)
        {
            var deleted = await KudosRepo.DeleteSingleKudos(kudosId);
            if (!deleted)
            {
                return;
            }
            KudosList = await KudosRepo.GetAllKudosStickers();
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
