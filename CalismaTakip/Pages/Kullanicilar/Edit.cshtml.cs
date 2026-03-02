using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CalismaTakip.Data;
using CalismaTakip.Models;

namespace CalismaTakip.Pages.Kullanicilar
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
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

        public async Task<IActionResult> OnPostAsync()
{
    if (Kullanici == null)
        return NotFound();

    var kullaniciDb = await _context.Kullanicilar
        .FindAsync(Kullanici.KullaniciID);

    if (kullaniciDb == null)
        return NotFound();

    kullaniciDb.AdSoyad = Kullanici.AdSoyad;
    kullaniciDb.Email = Kullanici.Email;

    await _context.SaveChangesAsync();

    return RedirectToPage("Index");
}
    }
}