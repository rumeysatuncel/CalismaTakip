using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CalismaTakip.Data;
using CalismaTakip.Models;

namespace CalismaTakip.Pages.Kullanicilar
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Kullanici? Kullanici { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(m => m.KullaniciID == id);

            if (Kullanici == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var kullanici = await _context.Kullanicilar.FindAsync(id);

            if (kullanici != null)
            {
                _context.Kullanicilar.Remove(kullanici);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}