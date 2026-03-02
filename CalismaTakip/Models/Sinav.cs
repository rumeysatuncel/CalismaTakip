using System;

namespace CalismaTakip.Models
{
    public class Sinav
    {
        public int SinavID { get; set; }

        public int DersID { get; set; }
        public Ders Ders { get; set; } = null!;

        public string SinavAdi { get; set; } = null!;
        public DateTime SinavTarihi { get; set; }
        public int HedefCalismaSaati { get; set; }

        public DateTime OlusturmaTarihi { get; set; }
    }
}