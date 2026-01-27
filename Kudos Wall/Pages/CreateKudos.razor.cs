using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Kudos_Wall.Services.Interfaces;


namespace Kudos_Wall.Pages {
    public partial class CreateKudos : ComponentBase
    {
        [Inject]
        public AppKudosDbContext? Context { get; set; }
        [Inject]
        public NavigationManager navigationManager { get; set; } = null!;

        [Inject]
        public IAuthService AuthService { get; set; } = null!;

        [Inject]
        public IJSRuntime JS { get; set; } = null!; 

        public List<ApplicationUser> StaffList { get; set; } = new();

        public List<CompanyValue> CompanyValueList { get; set; } = new();
        private string CurrentUserId { get; set; } = null!;

        public KudosSticker? NewKudos { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            await CheckUserLoggedIn();

            if (Context is not null)
            {
                StaffList = await Context.Users.Where(u => u.Id != CurrentUserId).OrderBy(n => n.Name).ToListAsync();
            }

            CompanyValueList = await Context.CompanyValues.OrderBy(k => k.Name).ToListAsync();
        }

        public async Task CreateNewKudos()
        {
            await CheckUserLoggedIn();
        
            if (NewKudos is not null && !string.IsNullOrEmpty(CurrentUserId) && NewKudos.CompanyIDValue != 0)
            {
                NewKudos.GiverId = CurrentUserId;
                Context.KudosStickers.Add(NewKudos);
                await Context.SaveChangesAsync();

                await JS.InvokeVoidAsync("kudosConfettiCelebrate");
                await Task.Delay(700);

                navigationManager.NavigateTo("/");
            }
        }

        private async Task CheckUserLoggedIn()
        {
            if (!string.IsNullOrWhiteSpace(CurrentUserId))
                return;

            CurrentUserId = await AuthService.GetCurrentUserId();
        }

    }

}