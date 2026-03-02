using System;
using System.Collections.Generic;

namespace CalismaTakip.Models
{
    public class Kullanici
    {
        public int KullaniciID { get; set; }

        public string AdSoyad { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string SifreHash { get; set; } = null!;

        public DateTime OlusturmaTarihi { get; set; }

        public List<Ders> Dersler { get; set; } = new List<Ders>();
    }
}