using System;

namespace otomobil_takip.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Notlar { get; set; } = string.Empty;

        public override string ToString()
        {
            return AdSoyad + " (" + Telefon + ")";
        }
    }
}
