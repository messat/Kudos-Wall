using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

namespace Kudos_Wall.Pages
{
    public partial class Index
    {
        [Inject]
        public AppKudosDbContext Context { get; set; }
        public List<KudosSticker> KudosList { get; set; } = new();

        //public Index()
        //{
        //}

        protected override async Task OnInitializedAsync()
        {
            KudosList = await Context.KudosStickers.Include(s => s.Giver).Include(r => r.Receiver).Include(k => k.CompanyVal).ToListAsync();
        }


    }
}
