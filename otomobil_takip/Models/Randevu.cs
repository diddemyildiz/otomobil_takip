using System;

namespace otomobil_takip.Models
{
    public class Randevu
    {
        public int Id { get; set; }
        public int AracId { get; set; }
        public int HizmetId { get; set; }
        public DateTime RandevuTarihi { get; set; }
        public string Durum { get; set; } = "Bekliyor";
        public string SikayetAciklama { get; set; } = string.Empty;

        public string Plaka { get; set; } = string.Empty;
        public string MusteriAdi { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string HizmetAdi { get; set; } = string.Empty;
    }
}