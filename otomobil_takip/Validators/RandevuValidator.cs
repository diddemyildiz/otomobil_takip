using System;
using System.Collections.Generic;
using otomobil_takip.Models;

namespace otomobil_takip.Validators
{
    public static class RandevuValidator
    {
        private static readonly HashSet<string> GecerliDurumlar = new HashSet<string>
        {
            "Bekliyor",
            "Islemde",
            "Tamamlandi",
            "Iptal"
        };

        public static bool Dogrula(Randevu randevu, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (randevu == null)
            {
                hataMesaji = "Randevu bilgisi boş olamaz.";
                return false;
            }

            if (randevu.AracId <= 0)
            {
                hataMesaji = "Lütfen randevu için bir araç seçin.";
                return false;
            }

            if (randevu.HizmetId <= 0)
            {
                hataMesaji = "Lütfen yapılacak bakım hizmetini seçin.";
                return false;
            }

            if (randevu.Id == 0 && randevu.RandevuTarihi.Date < DateTime.Today)
            {
                hataMesaji = "Geçmiş bir güne yeni randevu oluşturulamaz.";
                return false;
            }

            string durum = string.IsNullOrWhiteSpace(randevu.Durum) ? "Bekliyor" : randevu.Durum.Trim();
            if (!GecerliDurumlar.Contains(durum))
            {
                hataMesaji = "Geçersiz randevu durumu seçildi.";
                return false;
            }

            string sikayet = (randevu.SikayetAciklama ?? string.Empty).Trim();
            if (sikayet.Length > 1000)
            {
                hataMesaji = "Şikayet / açıklama en fazla 1000 karakter olabilir.";
                return false;
            }

            return true;
        }

        public static bool DurumGecerliMi(string durum)
        {
            return !string.IsNullOrWhiteSpace(durum) && GecerliDurumlar.Contains(durum.Trim());
        }
    }
}