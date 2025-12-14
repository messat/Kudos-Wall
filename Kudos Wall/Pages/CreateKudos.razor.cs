using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;


namespace Kudos_Wall.Pages {
    public partial class CreateKudos : ComponentBase
    {
        [Inject]
        public AppKudosDbContext? Context { get; set; }
        [Inject]
        public NavigationManager navigationManager { get; set; } = null!;
        [Inject]
        public AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

        [Inject]
        public IJSRuntime JS { get; set; } = null!; 

        public List<ApplicationUser> StaffList { get; set; } = new();

        public List<CompanyValue> CompanyValueList { get; set; } = new();

        public KudosSticker? NewKudos { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            var currentUserId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (Context is not null)
            {
                StaffList = await Context.Users.Where(u => u.Id != currentUserId).OrderBy(n => n.Name).ToListAsync();
            }

            CompanyValueList = await Context.CompanyValues.OrderBy(k => k.Name).ToListAsync();
        }

        public async Task CreateNewKudos()
        {
            
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            var currentUserId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
            if (NewKudos is not null && !string.IsNullOrEmpty(currentUserId) && NewKudos.CompanyIDValue != 0)
            {
                NewKudos.GiverId = currentUserId;
                Context.KudosStickers.Add(NewKudos);
                await Context.SaveChangesAsync();

                await JS.InvokeVoidAsync("kudosConfettiCelebrate");
                await Task.Delay(700);

                navigationManager.NavigateTo("/");
            }
        }
    }

}