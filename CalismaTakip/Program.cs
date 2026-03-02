// Entity Framework Core bileşenlerini kullanmak için gerekli ad alanı.
using Microsoft.EntityFrameworkCore;
// Uygulamanın veritabanı bağlamını (DbContext) içeren ad alanı.
using CalismaTakip.Data;

// Uygulama yapılandırıcısını (builder) komut satırı argümanları ile oluşturur.
var builder = WebApplication.CreateBuilder(args);

// Razor Pages desteğini servis koleksiyonuna ekler.
builder.Services.AddRazorPages();
// Session verilerini bellek üzerinde tutmak için dağıtık bellek önbelleğini ekler.
builder.Services.AddDistributedMemoryCache();
// Session davranışını yapılandırır.
builder.Services.AddSession(options =>
{
    // Session süresinin kullanıcı pasifliğine göre 8 saat olmasını sağlar.
    options.IdleTimeout = TimeSpan.FromHours(8);
    // Session çerezine istemci tarafı script erişimini kapatır.
    options.Cookie.HttpOnly = true;
    // Session çerezini temel (zorunlu) çerez olarak işaretler.
    options.Cookie.IsEssential = true;
});

// Uygulamanın SQL Server veritabanı bağlantısını yapılandırır.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Yapılandırılan servislerden uygulama örneğini üretir.
var app = builder.Build();


// Uygulama geliştirme ortamında değilse üretim odaklı hata ve güvenlik ayarlarını uygular.
if (!app.Environment.IsDevelopment())
{
    // Hata durumlarında kullanıcıyı genel hata sayfasına yönlendirir.
    app.UseExceptionHandler("/Error");
    // Tarayıcıda HSTS başlığını etkinleştirerek HTTPS zorlamasını güçlendirir.
    app.UseHsts();
}

// HTTP isteklerini HTTPS'e yönlendirir.
app.UseHttpsRedirection();

// Endpoint yönlendirme altyapısını etkinleştirir.
app.UseRouting();
// Session middleware'ini istek hattına ekler.
app.UseSession();

// Yetkilendirme middleware'ini etkinleştirir.
app.UseAuthorization();

// Statik dosyaların map edilmesini sağlar.
app.MapStaticAssets();
// Razor Pages endpoint'lerini map eder ve statik varlık entegrasyonunu uygular.
app.MapRazorPages()
   .WithStaticAssets();

// Uygulamayı çalıştırır ve istek dinlemeye başlar.
app.Run();
