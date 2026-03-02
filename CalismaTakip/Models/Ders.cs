using System;

namespace CalismaTakip.Models
{
    public class Ders
    {
        public int DersID { get; set; }

        public int KullaniciID { get; set; }

        public string DersAdi { get; set; } = null!;

        public DateTime OlusturmaTarihi { get; set; }

        public Kullanici Kullanici { get; set; } = null!;
    }
}