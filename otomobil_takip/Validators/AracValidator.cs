using System;
using System.Globalization;
using System.Text.RegularExpressions;
using otomobil_takip.Models;

namespace otomobil_takip.Validators
{
    public static class AracValidator
    {
        public static bool Dogrula(Arac arac, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (arac == null)
            {
                hataMesaji = "Araç bilgisi boş olamaz.";
                return false;
            }

            if (arac.MusteriId <= 0)
            {
                hataMesaji = "Lütfen araç sahibi olan müşteriyi seçin.";
                return false;
            }

            string hamPlaka = (arac.Plaka ?? string.Empty).Trim().ToUpper(CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(hamPlaka))
            {
                hataMesaji = "Lütfen araç plakasını girin.";
                return false;
            }

            if (hamPlaka.Length > 15)
            {
                hataMesaji = "Plaka en fazla 15 karakter olabilir.";
                return false;
            }

            string bosluksuzPlaka = Regex.Replace(hamPlaka, @"\s+", string.Empty);
            if (!Regex.IsMatch(bosluksuzPlaka, @"^(0[1-9]|[1-7][0-9]|8[01])[A-Z]{1,3}[0-9]{2,5}$"))
            {
                hataMesaji = "Geçerli bir plaka girin (Örn: 55 ABC 123).";
                return false;
            }

            string marka = (arac.Marka ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(marka))
            {
                hataMesaji = "Lütfen araç markasını girin.";
                return false;
            }

            if (marka.Length > 50)
            {
                hataMesaji = "Marka en fazla 50 karakter olabilir.";
                return false;
            }

            string model = (arac.Model ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(model))
            {
                hataMesaji = "Lütfen araç modelini girin.";
                return false;
            }

            if (model.Length > 50)
            {
                hataMesaji = "Model en fazla 50 karakter olabilir.";
                return false;
            }

            int maxYil = DateTime.Now.Year + 1;
            if (arac.Yil != 0 && (arac.Yil < 1950 || arac.Yil > maxYil))
            {
                hataMesaji = "Araç yılı 1950 ile " + maxYil + " arasında olmalıdır.";
                return false;
            }

            if (arac.Kilometre < 0)
            {
                hataMesaji = "Kilometre sıfırdan küçük olamaz.";
                return false;
            }

            return true;
        }
    }
}