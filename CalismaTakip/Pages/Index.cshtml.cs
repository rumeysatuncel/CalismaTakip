// MVC action sonuç türleri için gerekli ad alanı.
using Microsoft.AspNetCore.Mvc;
// Razor Pages temel sınıfları için gerekli ad alanı.
using Microsoft.AspNetCore.Mvc.RazorPages;

// Sayfanın ait olduğu namespace.
namespace CalismaTakip.Pages;

// Anasayfa modelini temsil eden PageModel sınıfı.
public class IndexModel : PageModel
{
    // Bu sayfa için logger bağımlılığını saklar.
    private readonly ILogger<IndexModel> _logger;

    // Logger bağımlılığını constructor üzerinden alır.
    public IndexModel(ILogger<IndexModel> logger)
    {
        // Gelen logger nesnesini sınıf alanına atar.
        _logger = logger;
    }

    // Sayfa GET isteği aldığında çalışacak yaşam döngüsü metodudur.
    public void OnGet()
    {

    }
}
