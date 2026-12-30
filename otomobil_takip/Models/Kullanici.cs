using System;

namespace otomobil_takip.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string KullaniciAdi { get; set; } = string.Empty;
        public string SifreHash { get; set; } = string.Empty;
        public string Rol { get; set; } = "Calisan";
        public string GuvenlikSorusu { get; set; } = string.Empty;
        public string GuvenlikCevapHash { get; set; } = string.Empty;
        public bool Aktif { get; set; } = true;
        public DateTime OlusturmaTarihi { get; set; }

        public bool PatronMu
        {
            get { return Rol == "Patron"; }
        }

        public string RolGosterim
        {
            get { return Rol == "Patron" ? "Patron" : "Çalışan"; }
        }

        public string DurumGosterim
        {
            get { return Aktif ? "Aktif" : "Pasif"; }
        }
    }
}