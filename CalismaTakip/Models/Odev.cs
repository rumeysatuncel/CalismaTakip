using System;

namespace CalismaTakip.Models
{
    public class Odev
    {
        public int OdevID { get; set; }

        public int DersID { get; set; }
        public Ders Ders { get; set; } = null!;

        public string Baslik { get; set; } = null!;
        public DateTime TeslimTarihi { get; set; }

        public bool TamamlandiMi { get; set; }
        public DateTime? TamamlanmaTarihi { get; set; }

        public DateTime OlusturmaTarihi { get; set; }
    }
}