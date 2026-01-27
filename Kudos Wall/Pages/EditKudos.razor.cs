using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Authorization;
using Kudos_Wall.Services.Interfaces;

namespace Kudos_Wall.Pages
{
    public partial class EditKudos 
    {
        [Inject]
        public AppKudosDbContext? Context { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;

        [Inject]
        public IAuthService AuthService { get; set; } = null!;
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

            EditKudosCard = await Context.KudosStickers.Include(k => k.Giver).Include(k => k.Receiver).Include(k => k.CompanyVal).FirstOrDefaultAsync(k => k.KudosId == KudosId && k.GiverId == CurrentUserId);

            if(EditKudosCard == null)
            {
                AccessDenied = true;
                HasLoaded = true;
                return;
            }
            StaffList = await Context.Users.Where(n => n.Id != CurrentUserId).OrderBy(n => n.Name).ToListAsync();
            CompanyValueList = await Context.CompanyValues.OrderBy(n => n.Name).ToListAsync();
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

            var kudos = await Context.KudosStickers.FirstOrDefaultAsync(k => k.KudosId == KudosId && k.GiverId == CurrentUserId);
            if (kudos == null) {
                AccessDenied = true;
                return; 
            }

            kudos.Body = EditKudosCard.Body;
            kudos.ReceiverId = EditKudosCard.ReceiverId;
            kudos.CompanyIDValue = EditKudosCard.CompanyIDValue;
            await Context.SaveChangesAsync();
            NavigationManager.NavigateTo("/");
        }

        private async Task CheckUserLoggedIn()
        {
            if (!string.IsNullOrEmpty(CurrentUserId)) return;
            CurrentUserId = await AuthService.GetCurrentUserId();
        }

    }

}
