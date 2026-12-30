using System;
using System.Drawing;
using System.Windows.Forms;
using otomobil_takip.Models;
using otomobil_takip.Repositories;
using otomobil_takip.Services;
using otomobil_takip.Utils;

namespace otomobil_takip.Forms
{
    public class LoginForm : Form
    {
        private readonly KullaniciService _kullaniciService;

        private Label _lblBaglantiDurum;
        private Panel _panelGiris;
        private Panel _panelKurulum;

        // Normal giriş alanları
        private TextBox _txtGirisKullanici;
        private TextBox _txtGirisSifre;
        private CheckBox _chkGirisSifreGoster;
        private Label _lblGirisHata;
        private Button _btnGiris;
        private Button _btnSifremiUnuttum;

        // İlk kurulum (Patron) alanları
        private TextBox _txtKurulumAd;
        private TextBox _txtKurulumKullanici;
        private TextBox _txtKurulumSifre;
        private TextBox _txtKurulumSifreTekrar;
        private ComboBox _cmbKurulumSoru;
        private TextBox _txtKurulumCevap;
        private CheckBox _chkKurulumSifreGoster;
        private Label _lblKurulumHata;
        private Button _btnKurulumKaydet;

        // Hatalı giriş koruması
        private int _hataliDeneme = 0;
        private int _kilitKalanSaniye = 0;
        private Timer _kilitTimer;

        public Kullanici GirisYapanKullanici { get; private set; }

        public LoginForm()
        {
            _kullaniciService = new KullaniciService();
            GirisYapanKullanici = null;

            _kilitTimer = new Timer { Interval = 1000 };
            _kilitTimer.Tick += KilitTimer_Tick;

            ArayuzuOlustur();
            Load += delegate { DurumuKontrolEt(); };
            FormClosing += delegate
            {
                _kilitTimer.Stop();
                _kilitTimer.Dispose();
            };
        }

        private void ArayuzuOlustur()
        {
            Text = "Oto Servis Randevu Takip - Giriş";
            ClientSize = new Size(780, 510);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ThemeHelper.Beyaz;
            Font = ThemeHelper.FontNormal;
            AutoScaleMode = AutoScaleMode.None;

            // Sol siyah marka paneli
            Panel solPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 280,
                BackColor = ThemeHelper.Siyah
            };

            Panel kirmiziSerit = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(8, 510),
                BackColor = ThemeHelper.Kirmizi
            };

            Label lblMarka = new Label
            {
                Text = "OTO SERVİS",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = ThemeHelper.Beyaz,
                Location = new Point(30, 140),
                AutoSize = true
            };

            Label lblAltMarka = new Label
            {
                Text = "RANDEVU & BAKIM TAKİP",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = ThemeHelper.Kirmizi,
                Location = new Point(32, 182),
                AutoSize = true
            };

            Panel ayirici = new Panel
            {
                Location = new Point(32, 214),
                Size = new Size(210, 2),
                BackColor = ThemeHelper.SiyahHover
            };

            Label lblAciklama = new Label
            {
                Text = "Bu programa yalnızca yetkili Patron ve Çalışan hesapları ile giriş yapılabilir.",
                Font = ThemeHelper.FontNormal,
                ForeColor = Color.FromArgb(200, 200, 210),
                Location = new Point(32, 232),
                Size = new Size(216, 62)
            };

            _lblBaglantiDurum = new Label
            {
                Text = "● Kontrol ediliyor...",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.Beyaz,
                Location = new Point(32, 434),
                Size = new Size(216, 20)
            };

            Button btnYenile = new Button
            {
                Text = "Bağlantıyı Yenile",
                Location = new Point(32, 460),
                Size = new Size(216, 28)
            };
            btnYenile.BackColor = ThemeHelper.SiyahYumusak;
            btnYenile.ForeColor = ThemeHelper.Beyaz;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.FlatAppearance.BorderSize = 1;
            btnYenile.FlatAppearance.BorderColor = ThemeHelper.SiyahHover;
            btnYenile.Font = ThemeHelper.FontKucuk;
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.Click += delegate { DurumuKontrolEt(); };

            solPanel.Controls.AddRange(new Control[]
            {
                kirmiziSerit, lblMarka, lblAltMarka, ayirici, lblAciklama,
                _lblBaglantiDurum, btnYenile
            });

            // Sağ içerik alanı
            Panel sagPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.Beyaz
            };

            GirisPaneliniOlustur();
            KurulumPaneliniOlustur();

            sagPanel.Controls.Add(_panelGiris);
            sagPanel.Controls.Add(_panelKurulum);

            Controls.Add(sagPanel);
            Controls.Add(solPanel);
        }

        private void GirisPaneliniOlustur()
        {
            _panelGiris = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.Beyaz
            };

            Label lblBaslik = new Label
            {
                Text = "Giriş Yap",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(40, 74),
                AutoSize = true
            };

            Panel cizgi = new Panel
            {
                BackColor = ThemeHelper.Kirmizi,
                Location = new Point(42, 114),
                Size = new Size(64, 3)
            };

            Label lblAlt = new Label
            {
                Text = "Patron ve çalışan girişi",
                Font = ThemeHelper.FontNormal,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(42, 126),
                AutoSize = true
            };

            Label lblKullanici = new Label
            {
                Text = "Kullanıcı Adı",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(42, 168),
                AutoSize = true
            };

            _txtGirisKullanici = new TextBox
            {
                Location = new Point(42, 190),
                Size = new Size(416, 28),
                MaxLength = 50,
                Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSifre = new Label
            {
                Text = "Şifre",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(42, 232),
                AutoSize = true
            };

            _txtGirisSifre = new TextBox
            {
                Location = new Point(42, 254),
                Size = new Size(416, 28),
                MaxLength = 64,
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle
            };

            _chkGirisSifreGoster = new CheckBox
            {
                Text = "Şifreyi göster",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(42, 290),
                AutoSize = true
            };
            _chkGirisSifreGoster.CheckedChanged += delegate
            {
                _txtGirisSifre.UseSystemPasswordChar = !_chkGirisSifreGoster.Checked;
            };

            _lblGirisHata = new Label
            {
                Text = string.Empty,
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.Kirmizi,
                Location = new Point(42, 316),
                Size = new Size(416, 36)
            };

            _btnGiris = new Button
            {
                Text = "GİRİŞ YAP",
                Location = new Point(42, 358),
                Size = new Size(416, 42)
            };
            ThemeHelper.StilKirmiziButon(_btnGiris);
            _btnGiris.Click += BtnGiris_Click;

            _btnSifremiUnuttum = new Button
            {
                Text = "Şifremi Unuttum",
                Location = new Point(42, 412),
                Size = new Size(416, 34)
            };
            ThemeHelper.StilBeyazButon(_btnSifremiUnuttum);
            _btnSifremiUnuttum.ForeColor = ThemeHelper.Kirmizi;
            _btnSifremiUnuttum.Click += BtnSifremiUnuttum_Click;

            _panelGiris.Controls.AddRange(new Control[]
            {
                lblBaslik, cizgi, lblAlt,
                lblKullanici, _txtGirisKullanici,
                lblSifre, _txtGirisSifre,
                _chkGirisSifreGoster, _lblGirisHata,
                _btnGiris, _btnSifremiUnuttum
            });
        }

        private void KurulumPaneliniOlustur()
        {
            _panelKurulum = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.Beyaz,
                Visible = false
            };

            Label lblBaslik = new Label
            {
                Text = "İlk Kurulum: Patron Hesabı",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(40, 22),
                AutoSize = true
            };

            Panel cizgi = new Panel
            {
                BackColor = ThemeHelper.Kirmizi,
                Location = new Point(42, 54),
                Size = new Size(64, 3)
            };

            Label lblAlt = new Label
            {
                Text = "Sistemde kayıtlı kullanıcı yok. İlk Patron hesabını oluşturun.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(42, 63),
                AutoSize = true
            };

            Label lblAd = new Label
            {
                Text = "Patron Ad Soyad *",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(42, 92),
                AutoSize = true
            };
            _txtKurulumAd = new TextBox
            {
                Location = new Point(42, 112),
                Size = new Size(416, 26),
                MaxLength = 100,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblKul = new Label
            {
                Text = "Kullanıcı Adı * (boşluksuz, örn: patron)",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(42, 146),
                AutoSize = true
            };
            _txtKurulumKullanici = new TextBox
            {
                Location = new Point(42, 166),
                Size = new Size(416, 26),
                MaxLength = 50,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSif = new Label
            {
                Text = "Şifre * (en az 6 karakter)",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(42, 200),
                AutoSize = true
            };
            _txtKurulumSifre = new TextBox
            {
                Location = new Point(42, 220),
                Size = new Size(200, 26),
                MaxLength = 64,
                UseSystemPasswordChar = true,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSifT = new Label
            {
                Text = "Şifre (Tekrar) *",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(258, 200),
                AutoSize = true
            };
            _txtKurulumSifreTekrar = new TextBox
            {
                Location = new Point(258, 220),
                Size = new Size(200, 26),
                MaxLength = 64,
                UseSystemPasswordChar = true,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSoru = new Label
            {
                Text = "Güvenlik Sorusu * (Şifremi unuttum için)",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(42, 256),
                AutoSize = true
            };
            _cmbKurulumSoru = new ComboBox
            {
                Location = new Point(42, 276),
                Size = new Size(416, 26),
                DropDownStyle = ComboBoxStyle.DropDown,
                MaxLength = 200,
                Font = ThemeHelper.FontNormal
            };
            _cmbKurulumSoru.Items.AddRange(SifreHelper.HazirGuvenlikSorulari);
            _cmbKurulumSoru.SelectedIndex = 0;

            Label lblCevap = new Label
            {
                Text = "Güvenlik Sorusu Cevabı *",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(42, 312),
                AutoSize = true
            };
            _txtKurulumCevap = new TextBox
            {
                Location = new Point(42, 332),
                Size = new Size(416, 26),
                MaxLength = 100,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            _chkKurulumSifreGoster = new CheckBox
            {
                Text = "Şifreleri göster",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(42, 366),
                AutoSize = true
            };
            _chkKurulumSifreGoster.CheckedChanged += delegate
            {
                bool gizle = !_chkKurulumSifreGoster.Checked;
                _txtKurulumSifre.UseSystemPasswordChar = gizle;
                _txtKurulumSifreTekrar.UseSystemPasswordChar = gizle;
            };

            _lblKurulumHata = new Label
            {
                Text = string.Empty,
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.Kirmizi,
                Location = new Point(42, 390),
                Size = new Size(416, 32)
            };

            _btnKurulumKaydet = new Button
            {
                Text = "PATRON HESABINI OLUŞTUR",
                Location = new Point(42, 426),
                Size = new Size(416, 42)
            };
            ThemeHelper.StilKirmiziButon(_btnKurulumKaydet);
            _btnKurulumKaydet.Click += BtnKurulumKaydet_Click;

            _panelKurulum.Controls.AddRange(new Control[]
            {
                lblBaslik, cizgi, lblAlt,
                lblAd, _txtKurulumAd,
                lblKul, _txtKurulumKullanici,
                lblSif, _txtKurulumSifre,
                lblSifT, _txtKurulumSifreTekrar,
                lblSoru, _cmbKurulumSoru,
                lblCevap, _txtKurulumCevap,
                _chkKurulumSifreGoster, _lblKurulumHata,
                _btnKurulumKaydet
            });
        }

        private void DurumuKontrolEt()
        {
            string dbHata;
            bool bagli = DbHelper.BaglantiTest(out dbHata);
            if (!bagli)
            {
                _lblBaglantiDurum.Text = "● Bağlantı Yok";
                _lblBaglantiDurum.ForeColor = Color.FromArgb(248, 113, 113);
                _panelKurulum.Visible = false;
                _panelGiris.Visible = true;
                _btnGiris.Enabled = false;
                _btnSifremiUnuttum.Enabled = false;
                _lblGirisHata.Text = "MySQL bağlantısı yok. XAMPP'ta MySQL'i başlatıp 'Bağlantıyı Yenile'ye basın.";
                return;
            }

            _lblBaglantiDurum.Text = "● MySQL Bağlı";
            _lblBaglantiDurum.ForeColor = Color.FromArgb(74, 222, 128);

            bool kurulumGerekli;
            string durumHata;
            if (!_kullaniciService.IlkKurulumDurumu(out kurulumGerekli, out durumHata))
            {
                _panelKurulum.Visible = false;
                _panelGiris.Visible = true;
                _btnGiris.Enabled = false;
                _btnSifremiUnuttum.Enabled = false;
                _lblGirisHata.Text = durumHata;
                return;
            }

            if (kurulumGerekli)
            {
                _panelGiris.Visible = false;
                _panelKurulum.Visible = true;
                AcceptButton = _btnKurulumKaydet;
                _lblKurulumHata.Text = string.Empty;
                _txtKurulumAd.Focus();
            }
            else
            {
                _panelKurulum.Visible = false;
                _panelGiris.Visible = true;
                AcceptButton = _btnGiris;
                if (_kilitKalanSaniye <= 0)
                {
                    _btnGiris.Enabled = true;
                }
                _btnSifremiUnuttum.Enabled = true;
                _lblGirisHata.Text = string.Empty;
                _txtGirisKullanici.Focus();
            }
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            if (_kilitKalanSaniye > 0)
            {
                return;
            }

            _lblGirisHata.Text = string.Empty;
            string hata;
            Kullanici kullanici = _kullaniciService.GirisYap(_txtGirisKullanici.Text, _txtGirisSifre.Text, out hata);

            if (kullanici != null)
            {
                _hataliDeneme = 0;
                GirisYapanKullanici = kullanici;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            _hataliDeneme++;
            _lblGirisHata.Text = hata;
            _txtGirisSifre.SelectAll();
            _txtGirisSifre.Focus();

            if (_hataliDeneme >= 5)
            {
                _kilitKalanSaniye = 15;
                _btnGiris.Enabled = false;
                _btnGiris.Text = "BEKLEYİN (" + _kilitKalanSaniye + " sn)";
                _lblGirisHata.Text = "Çok fazla hatalı deneme yaptınız. Güvenlik için 15 saniye bekleyin.";
                _kilitTimer.Start();
            }
        }

        private void KilitTimer_Tick(object sender, EventArgs e)
        {
            _kilitKalanSaniye--;
            if (_kilitKalanSaniye <= 0)
            {
                _kilitTimer.Stop();
                _hataliDeneme = 0;
                _btnGiris.Enabled = true;
                _btnGiris.Text = "GİRİŞ YAP";
                _lblGirisHata.Text = string.Empty;
            }
            else
            {
                _btnGiris.Text = "BEKLEYİN (" + _kilitKalanSaniye + " sn)";
            }
        }

        private void BtnSifremiUnuttum_Click(object sender, EventArgs e)
        {
            using (SifremiUnuttumForm form = new SifremiUnuttumForm(_txtGirisKullanici.Text))
            {
                if (form.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(form.SifirlananKullaniciAdi))
                {
                    _txtGirisKullanici.Text = form.SifirlananKullaniciAdi;
                    _txtGirisSifre.Text = string.Empty;
                    _lblGirisHata.Text = string.Empty;
                    _txtGirisSifre.Focus();
                }
            }
        }

        private void BtnKurulumKaydet_Click(object sender, EventArgs e)
        {
            _lblKurulumHata.Text = string.Empty;
            string soru = _cmbKurulumSoru.Text;
            string hata;

            int id = _kullaniciService.IlkPatronOlustur(
                _txtKurulumAd.Text,
                _txtKurulumKullanici.Text,
                _txtKurulumSifre.Text,
                _txtKurulumSifreTekrar.Text,
                soru,
                _txtKurulumCevap.Text,
                out hata);

            if (id > 0)
            {
                string olusanKullaniciAdi = _txtKurulumKullanici.Text.Trim();
                _txtKurulumSifre.Text = string.Empty;
                _txtKurulumSifreTekrar.Text = string.Empty;
                _txtKurulumCevap.Text = string.Empty;

                UiHelper.BilgiGoster("Patron hesabı başarıyla oluşturuldu!\nŞimdi kullanıcı adınız ve şifrenizle giriş yapabilirsiniz.");
                DurumuKontrolEt();
                _txtGirisKullanici.Text = olusanKullaniciAdi;
                _txtGirisSifre.Focus();
            }
            else
            {
                _lblKurulumHata.Text = hata;
            }
        }
    }
}