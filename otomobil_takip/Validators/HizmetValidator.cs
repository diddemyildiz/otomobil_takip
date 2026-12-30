using System;
using otomobil_takip.Models;

namespace otomobil_takip.Validators
{
    public static class HizmetValidator
    {
        public static bool Dogrula(Hizmet hizmet, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (hizmet == null)
            {
                hataMesaji = "Hizmet bilgisi boş olamaz.";
                return false;
            }

            string ad = (hizmet.HizmetAdi ?? string.Empty).Trim();
            if (ad.Length < 2)
            {
                hataMesaji = "Lütfen hizmet adını girin (en az 2 karakter).";
                return false;
            }

            if (ad.Length > 100)
            {
                hataMesaji = "Hizmet adı en fazla 100 karakter olabilir.";
                return false;
            }

            if (hizmet.TahminiSureDk < 5 || hizmet.TahminiSureDk > 1440)
            {
                hataMesaji = "Tahmini süre 5 ile 1440 dakika arasında olmalıdır.";
                return false;
            }

            if (hizmet.TahminiUcret < 0)
            {
                hataMesaji = "Tahmini ücret sıfırdan küçük olamaz.";
                return false;
            }

            return true;
        }
    }
}