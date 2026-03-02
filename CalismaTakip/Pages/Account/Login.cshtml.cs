// ASP.NET Core Identity şifreleme/doğrulama altyapısını kullanmak için.
using Microsoft.AspNetCore.Identity;
// Session işlemleri (SetString, SetInt32 vb.) için.
using Microsoft.AspNetCore.Http;
// MVC action result tipleri için.
using Microsoft.AspNetCore.Mvc;
// Razor Pages PageModel temel sınıfı için.
using Microsoft.AspNetCore.Mvc.RazorPages;
// Uygulama DbContext erişimi için.
using CalismaTakip.Data;
// Kullanici modeli için.
using CalismaTakip.Models;
using System;
using System.Linq;

namespace CalismaTakip.Pages.Account
{
    // Giriş ve kayıt işlemlerini yöneten sayfa modeli.
    public class LoginModel : PageModel
    {
        // Veritabanı işlemlerinde kullanılacak context.
        private readonly ApplicationDbContext _context;
        // Kullanıcı şifresini hashlemek ve doğrulamak için hasher nesnesi.
        private readonly PasswordHasher<Kullanici> _passwordHasher = new();

        // Constructor üzerinden DbContext bağımlılığı alınır.
        public LoginModel(ApplicationDbContext context)
        {
            // Gelen context nesnesi sınıf içinde saklanır.
            _context = context;
        }

        // Formdan gelen Email değerini bağlar.
        [BindProperty]
        public string? Email { get; set; }

        // Formdan gelen şifre değerini bağlar.
        [BindProperty]
        public string? Sifre { get; set; }

        // Kayıt formundaki ad soyad bilgisini bağlar.
        [BindProperty]
        public string? AdSoyad { get; set; }

        // Kayıt formundaki şifre tekrar alanını bağlar.
        [BindProperty]
        public string? SifreTekrar { get; set; }

        // Hangi işlem butonuna basıldığını (Giris/Kayit) taşır.
        [BindProperty]
        public string? Islem { get; set; }

        // Sayfanın kayıt modunda açılması gerekip gerekmediğini tutar.
        public bool KayitModu { get; set; }

        // Login sayfası GET ile açıldığında mevcut session bilgilerini temizler.
        public void OnGet()
        {
            HttpContext.Session.Clear();
        }

        // Giriş/kayıt POST isteklerini işler.
        public IActionResult OnPost()
        {
            // KAYIT
            if (Islem == "Kayit")
            {
                // Hata durumunda formu kayıt sekmesinde tutmak için işaretler.
                KayitModu = true;
                // Kullanıcıdan gelen metinlerin baş/son boşluklarını temizler.
                Email = Email?.Trim();
                AdSoyad = AdSoyad?.Trim();

                // Email veya şifre boşsa doğrulama hatası döndürür.
                if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Sifre))
                {
                    ModelState.AddModelError("", "Email ve şifre zorunludur.");
                    return Page();
                }

                // Ad soyad boşsa doğrulama hatası döndürür.
                if (string.IsNullOrEmpty(AdSoyad))
                {
                    ModelState.AddModelError("", "Ad Soyad zorunludur.");
                    return Page();
                }

                // Şifre ile şifre tekrar alanlarının eşleştiğini kontrol eder.
                if (Sifre != SifreTekrar)
                {
                    ModelState.AddModelError("", "Şifreler uyuşmuyor.");
                    return Page();
                }

                // Minimum şifre uzunluğu kontrolünü yapar.
                if (Sifre.Length < 6)
                {
                    ModelState.AddModelError("", "Şifre en az 6 karakter olmalıdır.");
                    return Page();
                }

                // Aynı email ile daha önce kayıtlı kullanıcı var mı kontrol eder.
                var mevcutKullanici = _context.Kullanicilar
                    .FirstOrDefault(x => x.Email == Email);

                // Email zaten kayıtlıysa kullanıcıya hata döndürür.
                if (mevcutKullanici != null)
                {
                    ModelState.AddModelError("", "Bu email zaten kayıtlı.");
                    return Page();
                }

                // Yeni kullanıcı nesnesini oluşturur.
                var yeniKullanici = new Kullanici
                {
                    AdSoyad = AdSoyad!,
                    Email = Email!,
                    SifreHash = string.Empty,
                    OlusturmaTarihi = DateTime.Now
                };

                // Girilen şifreyi güvenli hash formatında saklanacak hale getirir.
                yeniKullanici.SifreHash = _passwordHasher.HashPassword(yeniKullanici, Sifre);

                // Yeni kullanıcıyı veritabanına ekler.
                _context.Kullanicilar.Add(yeniKullanici);
                // Veritabanı değişikliklerini kalıcı hale getirir.
                _context.SaveChanges();
                // Giriş yapan kullanıcı id bilgisini session'a yazar.
                HttpContext.Session.SetInt32("GirisYapanKullaniciId", yeniKullanici.KullaniciID);
                // Giriş yapan kullanıcı adını üst barda göstermek için session'a yazar.
                HttpContext.Session.SetString("GirisYapanAdSoyad", yeniKullanici.AdSoyad);

                // Kayıt sonrası kullanıcıyı ana sayfaya yönlendirir.
                return RedirectToPage("/AnaSayfa/AnaSayfa");
            }

            // GIRIS
            if (Islem == "Giris")
            {
                // Email alanındaki gereksiz boşlukları temizler.
                Email = Email?.Trim();

                // Email veya şifre boşsa form hatası döndürür.
                if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Sifre))
                {
                    ModelState.AddModelError("", "Email ve şifre giriniz.");
                    return Page();
                }

                // Girilen email'e ait kullanıcıyı veritabanından bulur.
                var kullanici = _context.Kullanicilar
                    .FirstOrDefault(x => x.Email == Email);

                // Kullanıcı bulunamazsa hatalı giriş mesajı döndürür.
                if (kullanici == null)
                {
                    ModelState.AddModelError("", "Email veya şifre yanlış.");
                    return Page();
                }

                // Şifre doğrulama sonucunu takip etmek için bayrak.
                var sifreDogrulandi = false;
                // Veritabanında saklanan hash/düz şifre değerini alır.
                var saklananSifre = kullanici.SifreHash ?? string.Empty;

                try
                {
                    // Saklanan hash ile girilen şifreyi karşılaştırır.
                    var verifyResult = _passwordHasher.VerifyHashedPassword(
                        kullanici,
                        saklananSifre,
                        Sifre);

                    // Şifre doğrulanmışsa başarılı kabul eder.
                    if (verifyResult == PasswordVerificationResult.Success ||
                        verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
                    {
                        sifreDogrulandi = true;

                        // Hash formatı güncel değilse yeni formatla tekrar hashleyip saklar.
                        if (verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
                        {
                            kullanici.SifreHash = _passwordHasher.HashPassword(kullanici, Sifre);
                            _context.SaveChanges();
                        }
                    }
                }
                // Bozuk/legacy hash formatı varsa exception almamak için yakalar.
                catch (FormatException)
                {
                }

                // Hash doğrulaması başarısızsa legacy düz şifre geçiş kontrolü yapar.
                if (!sifreDogrulandi)
                {
                    if (saklananSifre == Sifre)
                    {
                        // Legacy düz şifreyi güvenli hash'e çevirerek migrate eder.
                        kullanici.SifreHash = _passwordHasher.HashPassword(kullanici, Sifre);
                        _context.SaveChanges();
                        sifreDogrulandi = true;
                    }
                }

                // Hiçbir doğrulama yolu başarılı değilse girişi reddeder.
                if (!sifreDogrulandi)
                {
                    ModelState.AddModelError("", "Email veya şifre yanlış.");
                    return Page();
                }

                // Başarılı girişte kullanıcı bilgilerini session'a yazar.
                HttpContext.Session.SetInt32("GirisYapanKullaniciId", kullanici.KullaniciID);
                HttpContext.Session.SetString("GirisYapanAdSoyad", kullanici.AdSoyad);

                // Giriş başarılıysa ana sayfaya yönlendirir.
                return RedirectToPage("/AnaSayfa/AnaSayfa");
            }

            // Beklenen işlem değeri gelmediyse aynı sayfayı tekrar gösterir.
            return Page();
        }
    }
}
