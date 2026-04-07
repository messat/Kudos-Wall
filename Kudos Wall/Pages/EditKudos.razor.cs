using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Authorization;
using Kudos_Wall.Services.Interfaces;
using Kudos_Wall.Repositories.Interfaces;

namespace Kudos_Wall.Pages
{
    public partial class EditKudos 
    {
        [Inject]
        public IKudosRepository KudosRepo { get; set; } = null!;

        [Inject]
        public IAuthService AuthService { get; set; } = null!;
        [Inject]
        public IUserRepository UserRepo { get; set; } = null!;
        [Inject]
        public ICompanyValueRepository CompanyValueRepo { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        public List<ApplicationUser> StaffList { get; set; } = new();
        public List<CompanyValue> CompanyValueList { get; set; } = new();
        public KudosSticker? EditKudosCard { get; set; } = new();
        public bool AccessDenied { get; set; }

        public bool HasLoaded { get; set; }
        private string? CurrentUserId { get; set; }

        [Parameter]
        public int KudosId { get; set; }

        protected override async Task OnParametersSetAsync()
        {
            await CheckUserLoggedIn();

            HasLoaded = false;
            AccessDenied = false;

            EditKudosCard = await KudosRepo.EditSingleKudosCardOwnerByUser(KudosId, CurrentUserId);
            if(EditKudosCard == null || string.IsNullOrWhiteSpace(CurrentUserId))
            {
                AccessDenied = true;
                HasLoaded = true;
                return;
            }
            StaffList = await UserRepo.GetAllStaffListExcludingUser(CurrentUserId);
            CompanyValueList = await CompanyValueRepo.GetAllCompanyValues();
            HasLoaded = true;
        }

        public async Task EditKudosCardSubmit()
        {
            await CheckUserLoggedIn();

            if (EditKudosCard == null)
            {
                AccessDenied = true;
                return;
            }

            var kudos = await KudosRepo.GetSingleKudosByIdAndUserOwner(KudosId, CurrentUserId);
            if (kudos == null) {
                AccessDenied = true;
                return; 
            }

            await KudosRepo.SaveEditedKudosCard(kudos, EditKudosCard);
            NavigationManager.NavigateTo("/");
        }

        private async Task CheckUserLoggedIn()
        {
            if (!string.IsNullOrEmpty(CurrentUserId)) return;
            CurrentUserId = await AuthService.GetCurrentUserId();
        }

    }

}
