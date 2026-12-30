using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using otomobil_takip.Models;
using otomobil_takip.Repositories;
using otomobil_takip.Services;
using otomobil_takip.Utils;

namespace otomobil_takip.Forms
{
    public class MainForm : Form
    {
        private readonly Kullanici _aktifKullanici;
        private readonly RandevuService _randevuService;
        private readonly MusteriService _musteriService;
        private readonly AracService _aracService;
        private readonly HizmetService _hizmetService;

        private Panel _solMenuPanel;
        private Panel _ustBaslikPanel;
        private Panel _icerikPanel;
        private Panel _dashboardPanel;

        private Label _lblSayfaBaslik;
        private Label _lblSayfaAltBaslik;
        private Label _lblBaglantiDurum;
        private Label _lblTarih;

        private Button _btnMenuAnaSayfa;
        private Button _btnMenuRandevular;
        private Button _btnMenuMusteriler;
        private Button _btnMenuAraclar;
        private Button _btnMenuHizmetler;
        private Button _btnMenuKullanicilar;

        private Label _lblKartBugunSayi;
        private Label _lblKartBekleyenSayi;
        private Label _lblKartIslemdeSayi;
        private Label _lblKartTamamlananSayi;
        private Label _lblOzetSerit;
        private Label _lblDashboardTabloBaslik;
        private Button _btnDashboardBugun;
        private Button _btnDashboardTumu;
        private DataGridView _gridDashboard;
        private bool _dashboardSadeceBugun = true;

        private RandevularForm _randevularForm;
        private MusterilerForm _musterilerForm;
        private AraclarForm _araclarForm;
        private HizmetlerForm _hizmetlerForm;
        private KullanicilarForm _kullanicilarForm;
        private bool _ilkHataGosterildi = false;

        public bool CikisYapildi { get; private set; }

        public MainForm(Kullanici aktifKullanici)
        {
            _aktifKullanici = aktifKullanici;
            CikisYapildi = false;

            _randevuService = new RandevuService();
            _musteriService = new MusteriService();
            _aracService = new AracService();
            _hizmetService = new HizmetService();

            ArayuzuOlustur();
            Load += delegate
            {
                BaglantiDurumunuGuncelle(true);
                SayfaAc("dashboard");
            };
        }

        private void ArayuzuOlustur()
        {
            Text = "Oto Servis Randevu ve Bakım Takip Sistemi (" + _aktifKullanici.AdSoyad + " - " + _aktifKullanici.RolGosterim + ")";
            Size = new Size(1280, 760);
            MinimumSize = new Size(1060, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ThemeHelper.ArkaPlan;
            Font = ThemeHelper.FontNormal;
            AutoScaleMode = AutoScaleMode.None;

            // Sol siyah menü paneli
            _solMenuPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 232,
                BackColor = ThemeHelper.Siyah
            };

            Panel logoSerit = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(6, 92),
                BackColor = ThemeHelper.Kirmizi
            };

            Label lblMarkaUst = new Label
            {
                Text = "OTO SERVİS",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = ThemeHelper.Beyaz,
                Location = new Point(22, 20),
                AutoSize = true
            };

            Label lblMarkaAlt = new Label
            {
                Text = "RANDEVU & BAKIM TAKİP",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = ThemeHelper.Kirmizi,
                Location = new Point(23, 50),
                AutoSize = true
            };

            Panel logoAyirici = new Panel
            {
                Location = new Point(18, 90),
                Size = new Size(196, 1),
                BackColor = ThemeHelper.SiyahHover
            };

            _btnMenuAnaSayfa = MenuButonOlustur("Ana Sayfa", 106, "dashboard");
            _btnMenuRandevular = MenuButonOlustur("Randevular", 152, "randevular");
            _btnMenuMusteriler = MenuButonOlustur("Müşteriler", 198, "musteriler");
            _btnMenuAraclar = MenuButonOlustur("Araçlar", 244, "araclar");
            _btnMenuHizmetler = MenuButonOlustur("Hizmetler", 290, "hizmetler");
            _btnMenuKullanicilar = MenuButonOlustur("Kullanıcılar", 336, "kullanicilar");

            if (!_aktifKullanici.PatronMu)
            {
                _btnMenuHizmetler.Visible = false;
                _btnMenuKullanicilar.Visible = false;
            }

            // Alt kullanıcı + MySQL durum alanı
            Panel durumPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 168,
                BackColor = ThemeHelper.SiyahYumusak
            };

            Label lblAktifKullanici = new Label
            {
                Text = _aktifKullanici.AdSoyad,
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.Beyaz,
                Location = new Point(16, 12),
                Size = new Size(200, 20),
                AutoEllipsis = true
            };

            Label lblAktifRol = new Label
            {
                Text = _aktifKullanici.PatronMu ? "YETKİ: PATRON" : "YETKİ: ÇALIŞAN",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = _aktifKullanici.PatronMu ? ThemeHelper.Kirmizi : Color.FromArgb(161, 161, 170),
                Location = new Point(16, 32),
                Size = new Size(200, 16)
            };

            Button btnCikis = new Button
            {
                Text = "Çıkış Yap",
                Location = new Point(16, 54),
                Size = new Size(200, 26)
            };
            ThemeHelper.StilKirmiziButon(btnCikis);
            btnCikis.Font = ThemeHelper.FontKucuk;
            btnCikis.Click += delegate
            {
                if (UiHelper.OnayAl("Oturumu kapatıp giriş ekranına dönmek istediğinize emin misiniz?"))
                {
                    CikisYapildi = true;
                    Close();
                }
            };

            Panel altAyirici = new Panel
            {
                Location = new Point(16, 89),
                Size = new Size(200, 1),
                BackColor = ThemeHelper.SiyahHover
            };

            _lblBaglantiDurum = new Label
            {
                Text = "● Kontrol ediliyor...",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.Beyaz,
                Location = new Point(16, 97),
                Size = new Size(200, 18)
            };

            _lblTarih = new Label
            {
                Text = DateTime.Now.ToString("dd MMMM yyyy, dddd", new CultureInfo("tr-TR")),
                Font = ThemeHelper.FontKucuk,
                ForeColor = Color.FromArgb(180, 180, 190),
                Location = new Point(16, 115),
                Size = new Size(200, 16)
            };

            Button btnTest = new Button
            {
                Text = "Bağlantıyı Yenile",
                Location = new Point(16, 134),
                Size = new Size(200, 24)
            };
            btnTest.BackColor = ThemeHelper.Siyah;
            btnTest.ForeColor = ThemeHelper.Beyaz;
            btnTest.FlatStyle = FlatStyle.Flat;
            btnTest.FlatAppearance.BorderSize = 1;
            btnTest.FlatAppearance.BorderColor = ThemeHelper.SiyahHover;
            btnTest.Font = ThemeHelper.FontKucuk;
            btnTest.Cursor = Cursors.Hand;
            btnTest.Click += delegate
            {
                if (BaglantiDurumunuGuncelle(false))
                {
                    UiHelper.BilgiGoster("Veritabanı bağlantısı aktif ve sorunsuz çalışıyor.");
                }
            };

            durumPanel.Controls.AddRange(new Control[]
            {
                lblAktifKullanici, lblAktifRol, btnCikis,
                altAyirici, _lblBaglantiDurum, _lblTarih, btnTest
            });

            _solMenuPanel.Controls.AddRange(new Control[]
            {
                logoSerit, lblMarkaUst, lblMarkaAlt, logoAyirici,
                _btnMenuAnaSayfa, _btnMenuRandevular, _btnMenuMusteriler,
                _btnMenuAraclar, _btnMenuHizmetler, _btnMenuKullanicilar,
                durumPanel
            });

            // Üst başlık çubuğu
            _ustBaslikPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = ThemeHelper.Beyaz
            };
            _ustBaslikPanel.Paint += delegate (object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(ThemeHelper.Kenarlik, 1))
                {
                    e.Graphics.DrawLine(pen, 0, _ustBaslikPanel.Height - 1, _ustBaslikPanel.Width, _ustBaslikPanel.Height - 1);
                }
            };

            _lblSayfaBaslik = new Label
            {
                Text = "Ana Sayfa",
                Font = ThemeHelper.FontBaslik,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(22, 12),
                AutoSize = true
            };

            _lblSayfaAltBaslik = new Label
            {
                Text = "Günlük randevu özeti ve servis durumu",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(24, 42),
                AutoSize = true
            };

            Panel sagAksiyonPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 175,
                BackColor = ThemeHelper.Beyaz
            };

            Button btnHizliRandevu = new Button
            {
                Text = "+ Randevu Oluştur",
                Location = new Point(0, 17),
                Size = new Size(155, 36)
            };
            ThemeHelper.StilKirmiziButon(btnHizliRandevu);
            btnHizliRandevu.Click += delegate { SayfaAc("randevular"); };
            sagAksiyonPanel.Controls.Add(btnHizliRandevu);

            _ustBaslikPanel.Controls.Add(_lblSayfaBaslik);
            _ustBaslikPanel.Controls.Add(_lblSayfaAltBaslik);
            _ustBaslikPanel.Controls.Add(sagAksiyonPanel);

            // Orta içerik alanı
            _icerikPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.ArkaPlan
            };

            DashboardPaneliniOlustur();

            Controls.Add(_icerikPanel);
            Controls.Add(_ustBaslikPanel);
            Controls.Add(_solMenuPanel);
        }

        private void DashboardPaneliniOlustur()
        {
            _dashboardPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.ArkaPlan,
                Padding = new Padding(20)
            };

            // 4 özet KPI kartı
            TableLayoutPanel kpiTablo = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 118,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = ThemeHelper.ArkaPlan
            };
            kpiTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            kpiTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            kpiTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            kpiTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            kpiTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            kpiTablo.Controls.Add(KpiKartOlustur("Bugünkü Randevu", "Aktif randevular", ThemeHelper.Kirmizi, out _lblKartBugunSayi, 12), 0, 0);
            kpiTablo.Controls.Add(KpiKartOlustur("Bekleyen İşler", "Onay / sıra bekliyor", Color.FromArgb(217, 119, 6), out _lblKartBekleyenSayi, 12), 1, 0);
            kpiTablo.Controls.Add(KpiKartOlustur("İşlemdeki Araçlar", "Ustada / liftte", Color.FromArgb(37, 99, 235), out _lblKartIslemdeSayi, 12), 2, 0);
            kpiTablo.Controls.Add(KpiKartOlustur("Tamamlanan", "Teslime hazır / bitti", Color.FromArgb(22, 163, 74), out _lblKartTamamlananSayi, 0), 3, 0);

            Panel bosluk1 = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = ThemeHelper.ArkaPlan };

            // Hızlı kısayol ve genel istatistik çubuğu
            Panel hizliBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = ThemeHelper.Beyaz
            };
            KenarlikCiz(hizliBar);

            _lblOzetSerit = new Label
            {
                Text = "Toplam Müşteri: 0   •   Kayıtlı Araç: 0   •   Hizmet Türü: 0",
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(16, 17),
                AutoSize = true
            };

            Button btnMusteriGit = new Button { Text = "Müşteriler", Size = new Size(92, 32), Location = new Point(400, 10) };
            ThemeHelper.StilBeyazButon(btnMusteriGit);
            btnMusteriGit.Click += delegate { SayfaAc("musteriler"); };

            Button btnAracGit = new Button { Text = "Araçlar", Size = new Size(80, 32), Location = new Point(500, 10) };
            ThemeHelper.StilBeyazButon(btnAracGit);
            btnAracGit.Click += delegate { SayfaAc("araclar"); };

            Button btnYenileDash = new Button { Text = "Yenile", Size = new Size(76, 32), Location = new Point(588, 10) };
            ThemeHelper.StilSiyahButon(btnYenileDash);
            btnYenileDash.Click += delegate
            {
                BaglantiDurumunuGuncelle(false);
                DashboardYukle();
            };

            hizliBar.Controls.AddRange(new Control[] { _lblOzetSerit, btnMusteriGit, btnAracGit, btnYenileDash });
            hizliBar.Resize += delegate
            {
                int sag = hizliBar.ClientSize.Width - 14;
                btnYenileDash.Left = sag - btnYenileDash.Width;
                btnAracGit.Left = btnYenileDash.Left - btnAracGit.Width - 8;
                btnMusteriGit.Left = btnAracGit.Left - btnMusteriGit.Width - 8;
            };

            Panel bosluk2 = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = ThemeHelper.ArkaPlan };

            // Randevu özet tablosu kartı
            Panel tabloKart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.Beyaz
            };
            KenarlikCiz(tabloKart);

            Panel tabloUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = ThemeHelper.Beyaz
            };

            _lblDashboardTabloBaslik = new Label
            {
                Text = "Bugünkü Randevular",
                Font = ThemeHelper.FontAltBaslik,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(16, 15),
                AutoSize = true
            };

            _btnDashboardBugun = new Button { Text = "Bugün", Size = new Size(76, 30), Location = new Point(400, 11) };
            ThemeHelper.StilKirmiziButon(_btnDashboardBugun);
            _btnDashboardBugun.Click += delegate
            {
                _dashboardSadeceBugun = true;
                ThemeHelper.StilKirmiziButon(_btnDashboardBugun);
                ThemeHelper.StilBeyazButon(_btnDashboardTumu);
                DashboardYukle();
            };

            _btnDashboardTumu = new Button { Text = "Tüm Randevular", Size = new Size(122, 30), Location = new Point(484, 11) };
            ThemeHelper.StilBeyazButon(_btnDashboardTumu);
            _btnDashboardTumu.Click += delegate
            {
                _dashboardSadeceBugun = false;
                ThemeHelper.StilKirmiziButon(_btnDashboardTumu);
                ThemeHelper.StilBeyazButon(_btnDashboardBugun);
                DashboardYukle();
            };

            tabloUst.Controls.AddRange(new Control[] { _lblDashboardTabloBaslik, _btnDashboardBugun, _btnDashboardTumu });
            tabloUst.Resize += delegate
            {
                int sag = tabloUst.ClientSize.Width - 16;
                _btnDashboardTumu.Left = sag - _btnDashboardTumu.Width;
                _btnDashboardBugun.Left = _btnDashboardTumu.Left - _btnDashboardBugun.Width - 8;
            };

            Panel tabloSarici = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 0, 16, 14),
                BackColor = ThemeHelper.Beyaz
            };

            _gridDashboard = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false
            };
            ThemeHelper.StilTablo(_gridDashboard);
            _gridDashboard.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RandevuTarihi",
                HeaderText = "Tarih / Saat",
                FillWeight = 105,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" }
            });
            _gridDashboard.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Plaka",
                HeaderText = "Plaka",
                FillWeight = 85
            });
            _gridDashboard.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MusteriAdi",
                HeaderText = "Müşteri",
                FillWeight = 115
            });
            _gridDashboard.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telefon",
                HeaderText = "Telefon",
                FillWeight = 95
            });
            _gridDashboard.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "HizmetAdi",
                HeaderText = "Hizmet",
                FillWeight = 125
            });
            _gridDashboard.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Durum",
                HeaderText = "Durum",
                FillWeight = 80
            });
            _gridDashboard.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SikayetAciklama",
                HeaderText = "Şikayet / Not",
                FillWeight = 120
            });
            _gridDashboard.CellFormatting += GridDashboard_CellFormatting;
            tabloSarici.Controls.Add(_gridDashboard);

            tabloKart.Controls.Add(tabloSarici);
            tabloKart.Controls.Add(tabloUst);

            _dashboardPanel.Controls.Add(tabloKart);
            _dashboardPanel.Controls.Add(bosluk2);
            _dashboardPanel.Controls.Add(hizliBar);
            _dashboardPanel.Controls.Add(bosluk1);
            _dashboardPanel.Controls.Add(kpiTablo);
        }

        private Panel KpiKartOlustur(string baslik, string altAciklama, Color ustRenk, out Label sayiLabel, int sagBosluk)
        {
            Panel kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.Beyaz,
                Margin = new Padding(0, 0, sagBosluk, 0)
            };
            KenarlikCiz(kart);

            Panel ustCizgi = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = ustRenk
            };

            Label lblBaslik = new Label
            {
                Text = baslik,
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(16, 18),
                AutoSize = true
            };

            sayiLabel = new Label
            {
                Text = "0",
                Font = ThemeHelper.FontSayi,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(14, 42),
                AutoSize = true
            };

            Label lblAlt = new Label
            {
                Text = altAciklama,
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(16, 88),
                AutoSize = true
            };

            kart.Controls.AddRange(new Control[] { lblBaslik, sayiLabel, lblAlt, ustCizgi });
            return kart;
        }

        private Button MenuButonOlustur(string metin, int y, string sayfaAnahtari)
        {
            Button btn = new Button
            {
                Text = metin,
                Location = new Point(0, y),
                Size = new Size(232, 42)
            };
            ThemeHelper.StilMenuButon(btn, false);
            btn.Click += delegate { SayfaAc(sayfaAnahtari); };
            return btn;
        }

        private void SayfaAc(string sayfa)
        {
            if ((sayfa == "hizmetler" || sayfa == "kullanicilar") && !_aktifKullanici.PatronMu)
            {
                UiHelper.UyariGoster("Bu bölüme yalnızca Patron hesabı erişebilir.");
                return;
            }

            ThemeHelper.StilMenuButon(_btnMenuAnaSayfa, sayfa == "dashboard");
            ThemeHelper.StilMenuButon(_btnMenuRandevular, sayfa == "randevular");
            ThemeHelper.StilMenuButon(_btnMenuMusteriler, sayfa == "musteriler");
            ThemeHelper.StilMenuButon(_btnMenuAraclar, sayfa == "araclar");
            ThemeHelper.StilMenuButon(_btnMenuHizmetler, sayfa == "hizmetler");
            ThemeHelper.StilMenuButon(_btnMenuKullanicilar, sayfa == "kullanicilar");

            _icerikPanel.Controls.Clear();

            switch (sayfa)
            {
                case "randevular":
                    _lblSayfaBaslik.Text = "Randevular";
                    _lblSayfaAltBaslik.Text = "Yeni randevu oluştur, saat çakışmalarını kontrol et ve durum güncelle";
                    if (_randevularForm == null || _randevularForm.IsDisposed)
                    {
                        _randevularForm = new RandevularForm();
                        AltFormHazirla(_randevularForm);
                    }
                    else
                    {
                        _randevularForm.VerileriYenile();
                    }
                    _icerikPanel.Controls.Add(_randevularForm);
                    _randevularForm.Show();
                    break;

                case "musteriler":
                    _lblSayfaBaslik.Text = "Müşteriler";
                    _lblSayfaAltBaslik.Text = "Müşteri iletişim bilgileri ve notlarını yönet";
                    if (_musterilerForm == null || _musterilerForm.IsDisposed)
                    {
                        _musterilerForm = new MusterilerForm();
                        AltFormHazirla(_musterilerForm);
                    }
                    else
                    {
                        _musterilerForm.VerileriYenile();
                    }
                    _icerikPanel.Controls.Add(_musterilerForm);
                    _musterilerForm.Show();
                    break;

                case "araclar":
                    _lblSayfaBaslik.Text = "Araçlar";
                    _lblSayfaAltBaslik.Text = "Plaka, marka, model ve kilometre kayıtlarını takip et";
                    if (_araclarForm == null || _araclarForm.IsDisposed)
                    {
                        _araclarForm = new AraclarForm();
                        AltFormHazirla(_araclarForm);
                    }
                    else
                    {
                        _araclarForm.VerileriYenile();
                    }
                    _icerikPanel.Controls.Add(_araclarForm);
                    _araclarForm.Show();
                    break;

                case "hizmetler":
                    _lblSayfaBaslik.Text = "Hizmetler";
                    _lblSayfaAltBaslik.Text = "Bakım türlerini, tahmini süreleri ve ücretleri düzenle";
                    if (_hizmetlerForm == null || _hizmetlerForm.IsDisposed)
                    {
                        _hizmetlerForm = new HizmetlerForm();
                        AltFormHazirla(_hizmetlerForm);
                    }
                    else
                    {
                        _hizmetlerForm.VerileriYenile();
                    }
                    _icerikPanel.Controls.Add(_hizmetlerForm);
                    _hizmetlerForm.Show();
                    break;

                case "kullanicilar":
                    _lblSayfaBaslik.Text = "Kullanıcılar";
                    _lblSayfaAltBaslik.Text = "Çalışan ve Patron hesaplarını oluştur, düzenle ve şifre sıfırla";
                    if (_kullanicilarForm == null || _kullanicilarForm.IsDisposed)
                    {
                        _kullanicilarForm = new KullanicilarForm(_aktifKullanici);
                        AltFormHazirla(_kullanicilarForm);
                    }
                    else
                    {
                        _kullanicilarForm.VerileriYenile();
                    }
                    _icerikPanel.Controls.Add(_kullanicilarForm);
                    _kullanicilarForm.Show();
                    break;

                default:
                    _lblSayfaBaslik.Text = "Ana Sayfa";
                    _lblSayfaAltBaslik.Text = "Günlük randevu özeti ve servis durumu";
                    _icerikPanel.Controls.Add(_dashboardPanel);
                    DashboardYukle();
                    break;
            }
        }

        private void AltFormHazirla(Form form)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
        }

        private void DashboardYukle()
        {
            try
            {
                List<Randevu> tumRandevular = _randevuService.TumunuGetir();
                int musteriSayi = _musteriService.TumunuGetir().Count;
                int aracSayi = _aracService.TumunuGetir().Count;
                int hizmetSayi = _hizmetService.TumunuGetir().Count;

                int bugunSayi = tumRandevular.FindAll(r => r.RandevuTarihi.Date == DateTime.Today && r.Durum != "Iptal").Count;
                int bekleyenSayi = tumRandevular.FindAll(r => r.Durum == "Bekliyor").Count;
                int islemdeSayi = tumRandevular.FindAll(r => r.Durum == "Islemde").Count;
                int tamamlananSayi = tumRandevular.FindAll(r => r.Durum == "Tamamlandi").Count;

                _lblKartBugunSayi.Text = bugunSayi.ToString();
                _lblKartBekleyenSayi.Text = bekleyenSayi.ToString();
                _lblKartIslemdeSayi.Text = islemdeSayi.ToString();
                _lblKartTamamlananSayi.Text = tamamlananSayi.ToString();
                _lblOzetSerit.Text = "Toplam Müşteri: " + musteriSayi +
                                      "   •   Kayıtlı Araç: " + aracSayi +
                                      "   •   Hizmet Türü: " + hizmetSayi;

                List<Randevu> gosterilecek;
                if (_dashboardSadeceBugun)
                {
                    gosterilecek = tumRandevular.FindAll(r => r.RandevuTarihi.Date == DateTime.Today);
                    gosterilecek.Sort(delegate (Randevu a, Randevu b)
                    {
                        return a.RandevuTarihi.CompareTo(b.RandevuTarihi);
                    });
                    _lblDashboardTabloBaslik.Text = "Bugünkü Randevular (" + gosterilecek.Count + ")";
                }
                else
                {
                    gosterilecek = tumRandevular;
                    _lblDashboardTabloBaslik.Text = "Tüm Randevular (" + gosterilecek.Count + ")";
                }

                _gridDashboard.DataSource = null;
                _gridDashboard.DataSource = gosterilecek;
                _gridDashboard.ClearSelection();
            }
            catch (Exception ex)
            {
                _gridDashboard.DataSource = new List<Randevu>();
                _lblDashboardTabloBaslik.Text = "Veritabanına bağlanılamadı";
                if (!_ilkHataGosterildi)
                {
                    _ilkHataGosterildi = true;
                    UiHelper.UyariGoster("Veritabanına bağlanılamadı.\nLütfen XAMPP kontrol panelinde MySQL'in yeşil (çalışır) olduğundan emin olun.\n\nDetay: " + ex.Message);
                }
            }
        }

        private bool BaglantiDurumunuGuncelle(bool sessiz)
        {
            string hata;
            bool bagli = DbHelper.BaglantiTest(out hata);
            if (bagli)
            {
                _lblBaglantiDurum.Text = "● MySQL Bağlı";
                _lblBaglantiDurum.ForeColor = Color.FromArgb(74, 222, 128);
            }
            else
            {
                _lblBaglantiDurum.Text = "● Bağlantı Yok";
                _lblBaglantiDurum.ForeColor = Color.FromArgb(248, 113, 113);
                if (!sessiz)
                {
                    UiHelper.UyariGoster("MySQL bağlantısı kurulamadı!\nXAMPP'ta MySQL'i başlatıp tekrar deneyin.\n\nDetay: " + hata);
                }
            }
            return bagli;
        }

        private void GridDashboard_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (_gridDashboard.Columns[e.ColumnIndex].DataPropertyName == "Durum" && e.Value != null)
            {
                string hamDurum = e.Value.ToString();
                e.Value = UiHelper.DurumGosterim(hamDurum);
                e.CellStyle.BackColor = ThemeHelper.DurumArkaPlanRengi(hamDurum);
                e.CellStyle.ForeColor = ThemeHelper.DurumYaziRengi(hamDurum);
                e.CellStyle.Font = ThemeHelper.FontKalin;
                e.FormattingApplied = true;
            }
        }

        private void KenarlikCiz(Panel panel)
        {
            panel.Paint += delegate (object s, PaintEventArgs e)
            {
                ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle, ThemeHelper.Kenarlik, ButtonBorderStyle.Solid);
            };
        }
    }
}