using System;
using System.Linq;
using otomobil_takip.Models;

namespace otomobil_takip.Validators
{
    public static class MusteriValidator
    {
        public static bool Dogrula(Musteri musteri, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (musteri == null)
            {
                hataMesaji = "Müşteri bilgisi boş olamaz.";
                return false;
            }

            string adSoyad = (musteri.AdSoyad ?? string.Empty).Trim();
            if (adSoyad.Length < 2)
            {
                hataMesaji = "Lütfen müşteri ad soyadını girin (en az 2 karakter).";
                return false;
            }

            if (adSoyad.Length > 100)
            {
                hataMesaji = "Ad soyad en fazla 100 karakter olabilir.";
                return false;
            }

            string telefon = (musteri.Telefon ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(telefon))
            {
                hataMesaji = "Lütfen müşteri telefon numarasını girin.";
                return false;
            }

            if (telefon.Length > 15)
            {
                hataMesaji = "Telefon numarası en fazla 15 karakter olabilir.";
                return false;
            }

            string sadeceRakam = new string(telefon.Where(char.IsDigit).ToArray());
            if (sadeceRakam.Length < 10 || sadeceRakam.Length > 11)
            {
                hataMesaji = "Geçerli bir telefon numarası girin (Örn: 05551234567).";
                return false;
            }

            string notlar = (musteri.Notlar ?? string.Empty).Trim();
            if (notlar.Length > 255)
            {
                hataMesaji = "Not alanı en fazla 255 karakter olabilir.";
                return false;
            }

            return true;
        }
    }
}