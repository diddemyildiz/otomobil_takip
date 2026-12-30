using System;
using System.Drawing;
using System.Windows.Forms;
using otomobil_takip.Services;
using otomobil_takip.Utils;

namespace otomobil_takip.Forms
{
    public class SifremiUnuttumForm : Form
    {
        private readonly KullaniciService _kullaniciService;
        private string _bulunanKullaniciAdi = string.Empty;

        private TextBox _txtKullaniciAdi;
        private Button _btnSoruyuGetir;
        private Panel _panelAdim2;
        private Label _lblSoru;
        private TextBox _txtCevap;
        private TextBox _txtYeniSifre;
        private TextBox _txtYeniSifreTekrar;
        private CheckBox _chkSifreGoster;
        private Button _btnSifirla;

        public string SifirlananKullaniciAdi { get; private set; }

        public SifremiUnuttumForm(string varsayilanKullaniciAdi)
        {
            _kullaniciService = new KullaniciService();
            SifirlananKullaniciAdi = string.Empty;
            ArayuzuOlustur();

            if (!string.IsNullOrWhiteSpace(varsayilanKullaniciAdi))
            {
                _txtKullaniciAdi.Text = varsayilanKullaniciAdi.Trim();
            }
        }

        private void ArayuzuOlustur()
        {
            Text = "Şifremi Unuttum";
            ClientSize = new Size(460, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = ThemeHelper.Beyaz;
            Font = ThemeHelper.FontNormal;
            AutoScaleMode = AutoScaleMode.None;

            Label lblBaslik = new Label
            {
                Text = "Şifre Sıfırlama",
                Font = ThemeHelper.FontBaslik,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(28, 18),
                AutoSize = true
            };

            Panel kirmiziCizgi = new Panel
            {
                BackColor = ThemeHelper.Kirmizi,
                Location = new Point(28, 52),
                Size = new Size(58, 3)
            };

            Label lblAlt = new Label
            {
                Text = "Kullanıcı adınızı girip güvenlik sorunuzu yanıtlayın.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(28, 61),
                AutoSize = true
            };

            Label lblKullanici = new Label
            {
                Text = "Kullanıcı Adı *",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(28, 88),
                AutoSize = true
            };

            _txtKullaniciAdi = new TextBox
            {
                Location = new Point(28, 110),
                Size = new Size(264, 28),
                MaxLength = 50,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtKullaniciAdi.TextChanged += delegate
            {
                if (!string.Equals(_txtKullaniciAdi.Text.Trim(), _bulunanKullaniciAdi, StringComparison.OrdinalIgnoreCase))
                {
                    Adim2Sifirla();
                }
            };
            _txtKullaniciAdi.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SoruyuGetir();
                }
            };

            _btnSoruyuGetir = new Button
            {
                Text = "Soruyu Getir",
                Location = new Point(302, 108),
                Size = new Size(130, 30)
            };
            ThemeHelper.StilSiyahButon(_btnSoruyuGetir);
            _btnSoruyuGetir.Click += delegate { SoruyuGetir(); };

            _panelAdim2 = new Panel
            {
                Location = new Point(28, 152),
                Size = new Size(404, 268),
                BackColor = ThemeHelper.Beyaz,
                Enabled = false
            };

            Label lblSoruBaslik = new Label
            {
                Text = "Güvenlik Sorunuz",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(0, 6),
                AutoSize = true
            };

            Panel soruKutusu = new Panel
            {
                Location = new Point(0, 26),
                Size = new Size(404, 44),
                BackColor = ThemeHelper.ArkaPlan
            };
            soruKutusu.Paint += delegate (object s, PaintEventArgs e)
            {
                ControlPaint.DrawBorder(e.Graphics, soruKutusu.ClientRectangle, ThemeHelper.Kenarlik, ButtonBorderStyle.Solid);
            };

            _lblSoru = new Label
            {
                Text = "Önce yukarıdan kullanıcı adınızı buldurun.",
                Font = ThemeHelper.FontNormal,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(10, 6),
                Size = new Size(384, 32),
                TextAlign = ContentAlignment.MiddleLeft
            };
            soruKutusu.Controls.Add(_lblSoru);

            Label lblCevap = new Label
            {
                Text = "Güvenlik Cevabı *",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(0, 80),
                AutoSize = true
            };

            _txtCevap = new TextBox
            {
                Location = new Point(0, 100),
                Size = new Size(404, 28),
                MaxLength = 100,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblYeniSifre = new Label
            {
                Text = "Yeni Şifre (en az 6 karakter) *",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(0, 138),
                AutoSize = true
            };

            _txtYeniSifre = new TextBox
            {
                Location = new Point(0, 158),
                Size = new Size(194, 28),
                MaxLength = 64,
                UseSystemPasswordChar = true,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblYeniSifreTekrar = new Label
            {
                Text = "Yeni Şifre (Tekrar) *",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(210, 138),
                AutoSize = true
            };

            _txtYeniSifreTekrar = new TextBox
            {
                Location = new Point(210, 158),
                Size = new Size(194, 28),
                MaxLength = 64,
                UseSystemPasswordChar = true,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            _chkSifreGoster = new CheckBox
            {
                Text = "Şifreleri göster",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(0, 192),
                AutoSize = true
            };
            _chkSifreGoster.CheckedChanged += delegate
            {
                bool gizle = !_chkSifreGoster.Checked;
                _txtYeniSifre.UseSystemPasswordChar = gizle;
                _txtYeniSifreTekrar.UseSystemPasswordChar = gizle;
            };

            _btnSifirla = new Button
            {
                Text = "Şifreyi Sıfırla",
                Location = new Point(0, 222),
                Size = new Size(404, 40)
            };
            ThemeHelper.StilKirmiziButon(_btnSifirla);
            _btnSifirla.Click += BtnSifirla_Click;

            _panelAdim2.Controls.AddRange(new Control[]
            {
                lblSoruBaslik, soruKutusu,
                lblCevap, _txtCevap,
                lblYeniSifre, _txtYeniSifre,
                lblYeniSifreTekrar, _txtYeniSifreTekrar,
                _chkSifreGoster, _btnSifirla
            });

            Label lblNot = new Label
            {
                Text = "Güvenlik cevabınızı da unuttuysanız Patron kendi hesabıyla giriş yapıp 'Kullanıcılar' bölümünden şifrenizi sıfırlayabilir.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(28, 430),
                Size = new Size(404, 36)
            };

            Controls.AddRange(new Control[]
            {
                lblBaslik, kirmiziCizgi, lblAlt,
                lblKullanici, _txtKullaniciAdi, _btnSoruyuGetir,
                _panelAdim2, lblNot
            });
        }

        private void SoruyuGetir()
        {
            string hata;
            string soru = _kullaniciService.GuvenlikSorusuGetir(_txtKullaniciAdi.Text, out hata);
            if (string.IsNullOrEmpty(soru))
            {
                Adim2Sifirla();
                UiHelper.UyariGoster(hata);
                return;
            }

            _bulunanKullaniciAdi = _txtKullaniciAdi.Text.Trim();
            _lblSoru.Text = soru;
            _lblSoru.ForeColor = ThemeHelper.MetinKoyu;
            _panelAdim2.Enabled = true;
            _txtCevap.Focus();
        }

        private void Adim2Sifirla()
        {
            _bulunanKullaniciAdi = string.Empty;
            _panelAdim2.Enabled = false;
            _lblSoru.Text = "Önce yukarıdan kullanıcı adınızı buldurun.";
            _lblSoru.ForeColor = ThemeHelper.MetinSoluk;
            _txtCevap.Text = string.Empty;
            _txtYeniSifre.Text = string.Empty;
            _txtYeniSifreTekrar.Text = string.Empty;
        }

        private void BtnSifirla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_bulunanKullaniciAdi))
            {
                UiHelper.UyariGoster("Lütfen önce 'Soruyu Getir' butonuna tıklayın.");
                return;
            }

            string hata;
            if (_kullaniciService.SifremiUnuttumSifirla(
                _bulunanKullaniciAdi,
                _txtCevap.Text,
                _txtYeniSifre.Text,
                _txtYeniSifreTekrar.Text,
                out hata))
            {
                SifirlananKullaniciAdi = _bulunanKullaniciAdi;
                UiHelper.BilgiGoster("Şifreniz başarıyla sıfırlandı! Şimdi yeni şifrenizle giriş yapabilirsiniz.");
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                UiHelper.UyariGoster(hata);
            }
        }
    }
}