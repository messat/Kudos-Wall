using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;


namespace Kudos_Wall.Pages {
    public partial class CreateKudos : ComponentBase
    {
        [Inject]
        public AppKudosDbContext? Context { get; set; }
        [Inject]
        public NavigationManager navigationManager { get; set; } = null!;


        public List<Staff> StaffList { get; set; } = new();

        public List<CompanyValue> CompanyValueList { get; set; } = new();

        public KudosSticker? NewKudos { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            if (Context is not null)
            {
                StaffList = await Context.Staffs.OrderBy(n => n.Name).ToListAsync();
            }

            CompanyValueList = await Context.CompanyValues.OrderBy(k => k.Name).ToListAsync();
        }

        public async Task CreateNewKudos()
        {
            
            if(NewKudos.CompanyIDValue is not 0)
            {
                NewKudos.GiverId = 1;
                Context.KudosStickers.Add(NewKudos);
                await Context.SaveChangesAsync();
            }
                navigationManager.NavigateTo("/");
        }
    }

    }