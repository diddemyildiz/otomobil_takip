using System.Drawing;
using System.Windows.Forms;

namespace otomobil_takip.Utils
{
    public static class ThemeHelper
    {
        public static readonly Color Kirmizi = Color.FromArgb(211, 47, 47);
        public static readonly Color KirmiziHover = Color.FromArgb(183, 28, 28);
        public static readonly Color KirmiziKoyu = Color.FromArgb(142, 20, 20);
        public static readonly Color KirmiziAcik = Color.FromArgb(254, 226, 226);

        public static readonly Color Siyah = Color.FromArgb(24, 24, 27);
        public static readonly Color SiyahYumusak = Color.FromArgb(39, 39, 42);
        public static readonly Color SiyahHover = Color.FromArgb(63, 63, 70);

        public static readonly Color Beyaz = Color.FromArgb(255, 255, 255);
        public static readonly Color ArkaPlan = Color.FromArgb(244, 244, 245);
        public static readonly Color Kenarlik = Color.FromArgb(228, 228, 231);
        public static readonly Color MetinKoyu = Color.FromArgb(24, 24, 27);
        public static readonly Color MetinSoluk = Color.FromArgb(113, 113, 122);

        public static readonly Font FontBaslik = new Font("Segoe UI", 16f, FontStyle.Bold);
        public static readonly Font FontAltBaslik = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font FontSayi = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static readonly Font FontNormal = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font FontKalin = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontKucuk = new Font("Segoe UI", 8.5f, FontStyle.Regular);

        public static void StilKirmiziButon(Button btn)
        {
            btn.BackColor = Kirmizi;
            btn.ForeColor = Beyaz;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = KirmiziHover;
            btn.FlatAppearance.MouseDownBackColor = KirmiziKoyu;
            btn.Font = FontKalin;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StilSiyahButon(Button btn)
        {
            btn.BackColor = Siyah;
            btn.ForeColor = Beyaz;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = SiyahHover;
            btn.FlatAppearance.MouseDownBackColor = SiyahYumusak;
            btn.Font = FontKalin;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StilBeyazButon(Button btn)
        {
            btn.BackColor = Beyaz;
            btn.ForeColor = MetinKoyu;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Kenarlik;
            btn.FlatAppearance.MouseOverBackColor = ArkaPlan;
            btn.FlatAppearance.MouseDownBackColor = Kenarlik;
            btn.Font = FontKalin;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StilMenuButon(Button btn, bool aktif)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(18, 0, 0, 0);
            btn.Font = new Font("Segoe UI", 10f, aktif ? FontStyle.Bold : FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            if (aktif)
            {
                btn.BackColor = Kirmizi;
                btn.ForeColor = Beyaz;
                btn.FlatAppearance.MouseOverBackColor = KirmiziHover;
                btn.FlatAppearance.MouseDownBackColor = KirmiziKoyu;
            }
            else
            {
                btn.BackColor = Siyah;
                btn.ForeColor = Color.FromArgb(212, 212, 216);
                btn.FlatAppearance.MouseOverBackColor = SiyahYumusak;
                btn.FlatAppearance.MouseDownBackColor = SiyahHover;
            }
        }

        public static void StilTablo(DataGridView grid)
        {
            grid.BackgroundColor = Beyaz;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Kenarlik;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Siyah;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Beyaz;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Siyah;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Beyaz;
            grid.ColumnHeadersDefaultCellStyle.Font = FontKalin;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = Beyaz;
            grid.DefaultCellStyle.ForeColor = MetinKoyu;
            grid.DefaultCellStyle.SelectionBackColor = KirmiziAcik;
            grid.DefaultCellStyle.SelectionForeColor = KirmiziKoyu;
            grid.DefaultCellStyle.Font = FontNormal;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = MetinKoyu;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = KirmiziAcik;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = KirmiziKoyu;

            grid.RowTemplate.Height = 36;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static Color DurumArkaPlanRengi(string durum)
        {
            switch (durum)
            {
                case "Bekliyor":
                    return Color.FromArgb(254, 243, 199);
                case "Islemde":
                case "İşlemde":
                    return Color.FromArgb(219, 234, 254);
                case "Tamamlandi":
                case "Tamamlandı":
                    return Color.FromArgb(220, 252, 231);
                case "Iptal":
                case "İptal":
                    return KirmiziAcik;
                default:
                    return ArkaPlan;
            }
        }

        public static Color DurumYaziRengi(string durum)
        {
            switch (durum)
            {
                case "Bekliyor":
                    return Color.FromArgb(146, 64, 14);
                case "Islemde":
                case "İşlemde":
                    return Color.FromArgb(30, 64, 175);
                case "Tamamlandi":
                case "Tamamlandı":
                    return Color.FromArgb(22, 101, 52);
                case "Iptal":
                case "İptal":
                    return KirmiziKoyu;
                default:
                    return MetinKoyu;
            }
        }
    }
}