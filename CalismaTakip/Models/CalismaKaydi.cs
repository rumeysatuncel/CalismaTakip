using System;

namespace CalismaTakip.Models
{
    public class CalismaKaydi
    {
        public int CalismaKaydiID { get; set; }  // <-- PRIMARY KEY

        public int DersID { get; set; }
        public Ders Ders { get; set; } = null!;

        public DateTime CalismaTarihi { get; set; }
        public int CalismaSuresi { get; set; } // dakika
    }
}