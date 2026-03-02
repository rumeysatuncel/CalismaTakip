using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CalismaTakip.Data;
using CalismaTakip.Models;

namespace CalismaTakip.Pages.Kullanicilar
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();

        public async Task OnGetAsync()
        {
            Kullanicilar = await _context.Kullanicilar.ToListAsync();
        }
    }
}