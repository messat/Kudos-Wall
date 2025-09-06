using Kudos_Wall.Data;
using Kudos_Wall.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

namespace Kudos_Wall.Pages
{
    public partial class Index
    {
        [Inject]
        public AppKudosDbContext? Context { get; set; }
        public List<KudosSticker> KudosList { get; set; } = new();

        public string optionSelector { get; set; } = "0";

        protected override async Task OnInitializedAsync()
        {
            KudosList = await Context.KudosStickers.Include(s => s.Giver).Include(r => r.Receiver).Include(k => k.CompanyVal).ToListAsync();
        }
        public async Task FilterOptions()
        {
            
            var allKudos = await Context.KudosStickers.Include(s => s.Giver).Include(r => r.Receiver).Include(k => k.CompanyVal).ToListAsync();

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
            } else if (optionSelector == "4")
            {
                KudosList = allKudos.GroupBy(k => k.ReceiverId).OrderByDescending(g => g.Count()).SelectMany(g => g).ToList();
            }
            else
            {
                KudosList = allKudos;
            }
        }


    }
}
