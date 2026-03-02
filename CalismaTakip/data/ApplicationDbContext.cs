using Microsoft.EntityFrameworkCore;
using CalismaTakip.Models;

namespace CalismaTakip.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Ders> Dersler { get; set; }
        public DbSet<Sinav> Sinavlar { get; set; }
        public DbSet<Odev> Odevler { get; set; }
        public DbSet<CalismaKaydi> CalismaKayitlari { get; set; }
        
    }
}