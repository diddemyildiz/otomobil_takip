using System;
using System.Text.RegularExpressions;

namespace otomobil_takip.Validators
{
    public static class KullaniciValidator
    {
        public static bool KullaniciAdiGecerliMi(string kullaniciAdi, out string hataMesaji)
        {
            hataMesaji = string.Empty;
            string temiz = (kullaniciAdi ?? string.Empty).Trim();

            if (temiz.Length < 3 || temiz.Length > 50)
            {
                hataMesaji = "Kullanıcı adı 3 ile 50 karakter arasında olmalıdır.";
                return false;
            }

            if (!Regex.IsMatch(temiz, @"^[a-zA-Z0-9_.]+$"))
            {
                hataMesaji = "Kullanıcı adında sadece İngilizce harf, rakam, nokta veya alt çizgi kullanın (boşluksuz, örn: ahmet_usta).";
                return false;
            }

            return true;
        }

        public static bool SifreGecerliMi(string sifre, string sifreTekrar, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (string.IsNullOrEmpty(sifre) || sifre.Length < 6)
            {
                hataMesaji = "Şifre en az 6 karakter olmalıdır.";
                return false;
            }

            if (sifre.Length > 64)
            {
                hataMesaji = "Şifre en fazla 64 karakter olabilir.";
                return false;
            }

            if (sifre != sifreTekrar)
            {
                hataMesaji = "Girdiğiniz şifreler birbiriyle eşleşmiyor.";
                return false;
            }

            return true;
        }

        public static bool KullaniciBilgiDogrula(string adSoyad, string kullaniciAdi, string rol, string guvenlikSorusu, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            string temizAd = (adSoyad ?? string.Empty).Trim();
            if (temizAd.Length < 2 || temizAd.Length > 100)
            {
                hataMesaji = "Ad soyad 2 ile 100 karakter arasında olmalıdır.";
                return false;
            }

            if (!KullaniciAdiGecerliMi(kullaniciAdi, out hataMesaji))
            {
                return false;
            }

            if (rol != "Patron" && rol != "Calisan")
            {
                hataMesaji = "Geçersiz rol seçildi.";
                return false;
            }

            string temizSoru = (guvenlikSorusu ?? string.Empty).Trim();
            if (temizSoru.Length < 5 || temizSoru.Length > 200)
            {
                hataMesaji = "Lütfen geçerli bir güvenlik sorusu seçin veya yazın (en az 5 karakter).";
                return false;
            }

            return true;
        }

        public static bool GuvenlikCevabiGecerliMi(string cevap, out string hataMesaji)
        {
            hataMesaji = string.Empty;
            string temiz = (cevap ?? string.Empty).Trim();

            if (temiz.Length < 2 || temiz.Length > 100)
            {
                hataMesaji = "Güvenlik cevabı 2 ile 100 karakter arasında olmalıdır.";
                return false;
            }

            return true;
        }
    }
}