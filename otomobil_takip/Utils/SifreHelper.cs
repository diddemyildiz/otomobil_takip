using System;
using System.Globalization;
using System.Security.Cryptography;

namespace otomobil_takip.Utils
{
    public static class SifreHelper
    {
        private const int TuzBoyutu = 16;
        private const int OzetBoyutu = 32;
        private const int IterasyonSayisi = 20000;

        public static readonly string[] HazirGuvenlikSorulari = new string[]
        {
            "İlk arabanızın markası nedir?",
            "Çocukluk lakabınız nedir?",
            "İlkokul öğretmeninizin adı nedir?",
            "Doğduğunuz ilçe hangisidir?",
            "Annenizin kızlık soyadı nedir?",
            "En sevdiğiniz yemek nedir?"
        };

        public static string MetniHashle(string duzMetin)
        {
            byte[] tuz = new byte[TuzBoyutu];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(tuz);
            }

            byte[] ozet;
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(duzMetin ?? string.Empty, tuz, IterasyonSayisi))
            {
                ozet = pbkdf2.GetBytes(OzetBoyutu);
            }

            return Convert.ToBase64String(tuz) + ":" + Convert.ToBase64String(ozet);
        }

        public static bool MetinDogrula(string girilenMetin, string kayitliHash)
        {
            if (string.IsNullOrEmpty(girilenMetin) || string.IsNullOrWhiteSpace(kayitliHash))
            {
                return false;
            }

            string[] parcalar = kayitliHash.Split(':');
            if (parcalar.Length != 2)
            {
                return false;
            }

            byte[] tuz;
            byte[] beklenenOzet;
            try
            {
                tuz = Convert.FromBase64String(parcalar[0]);
                beklenenOzet = Convert.FromBase64String(parcalar[1]);
            }
            catch
            {
                return false;
            }

            byte[] hesaplananOzet;
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(girilenMetin, tuz, IterasyonSayisi))
            {
                hesaplananOzet = pbkdf2.GetBytes(beklenenOzet.Length);
            }

            int fark = beklenenOzet.Length ^ hesaplananOzet.Length;
            int minUzunluk = beklenenOzet.Length < hesaplananOzet.Length ? beklenenOzet.Length : hesaplananOzet.Length;
            for (int i = 0; i < minUzunluk; i++)
            {
                fark |= beklenenOzet[i] ^ hesaplananOzet[i];
            }
            return fark == 0;
        }

        public static string GuvenlikCevabiNormalize(string cevap)
        {
            return (cevap ?? string.Empty).Trim().ToLower(new CultureInfo("tr-TR"));
        }

        public static string GuvenlikCevabiHashle(string cevap)
        {
            return MetniHashle(GuvenlikCevabiNormalize(cevap));
        }

        public static bool GuvenlikCevabiDogrula(string girilenCevap, string kayitliHash)
        {
            return MetinDogrula(GuvenlikCevabiNormalize(girilenCevap), kayitliHash);
        }
    }
}