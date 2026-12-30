using System;
using System.Windows.Forms;

namespace otomobil_takip.Utils
{
    public static class UiHelper
    {
        private const string UygulamaBasligi = "Oto Servis Randevu Takip";

        public static void BilgiGoster(string mesaj)
        {
            MessageBox.Show(mesaj, UygulamaBasligi, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void UyariGoster(string mesaj)
        {
            MessageBox.Show(mesaj, UygulamaBasligi, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void HataGoster(string mesaj)
        {
            MessageBox.Show(mesaj, UygulamaBasligi, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool OnayAl(string mesaj)
        {
            DialogResult sonuc = MessageBox.Show(
                mesaj,
                UygulamaBasligi,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            return sonuc == DialogResult.Yes;
        }

        public static string DurumGosterim(string durumKodu)
        {
            switch (durumKodu)
            {
                case "Islemde":
                    return "İşlemde";
                case "Tamamlandi":
                    return "Tamamlandı";
                case "Iptal":
                    return "İptal";
                default:
                    return "Bekliyor";
            }
        }

        public static string DurumKodu(string durumMetni)
        {
            switch (durumMetni)
            {
                case "İşlemde":
                case "Islemde":
                    return "Islemde";
                case "Tamamlandı":
                case "Tamamlandi":
                    return "Tamamlandi";
                case "İptal":
                case "Iptal":
                    return "Iptal";
                case "Tümü":
                case "Tumu":
                    return "Tümü";
                default:
                    return "Bekliyor";
            }
        }

        public static void SadeceRakamGirisi(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public static void OndalikSayiGirisi(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
            {
                return;
            }

            TextBox tb = sender as TextBox;
            if ((e.KeyChar == ',' || e.KeyChar == '.') && tb != null &&
                !tb.Text.Contains(",") && !tb.Text.Contains("."))
            {
                return;
            }

            e.Handled = true;
        }
    }
}