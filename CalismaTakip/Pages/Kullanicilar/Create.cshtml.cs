using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CalismaTakip.Data;
using CalismaTakip.Models;

namespace CalismaTakip.Pages.Kullanicilar
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Kullanici Kullanici { get; set; } = new Kullanici();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Kullanici.OlusturmaTarihi = DateTime.Now;

            _context.Kullanicilar.Add(Kullanici);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}