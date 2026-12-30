using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using otomobil_takip.Models;
using otomobil_takip.Services;
using otomobil_takip.Utils;

namespace otomobil_takip.Forms
{
    public class HizmetlerForm : Form
    {
        private readonly HizmetService _hizmetService;
        private int _seciliId = 0;

        private Label _lblFormBaslik;
        private Label _lblModBilgi;
        private TextBox _txtHizmetAdi;
        private TextBox _txtSure;
        private TextBox _txtUcret;
        private Button _btnEkle;
        private Button _btnGuncelle;
        private Button _btnSil;
        private Button _btnTemizle;

        private Button _btnYenile;
        private DataGridView _grid;
        private Label _lblKayitSayisi;

        public HizmetlerForm()
        {
            _hizmetService = new HizmetService();
            ArayuzuOlustur();
            FormuTemizle();
            Listele();
        }

        public void VerileriYenile()
        {
            Listele();
        }

        private void ArayuzuOlustur()
        {
            Text = "Hizmet Yönetimi";
            BackColor = ThemeHelper.ArkaPlan;
            Font = ThemeHelper.FontNormal;
            Padding = new Padding(16);
            AutoScaleMode = AutoScaleMode.None;

            // Sol panel (Form alanı)
            Panel solPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 340,
                BackColor = ThemeHelper.Beyaz,
                AutoScroll = true
            };
            KenarlikCiz(solPanel);

            _lblFormBaslik = new Label
            {
                Text = "Yeni Hizmet",
                Font = ThemeHelper.FontAltBaslik,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(20, 18),
                Size = new Size(290, 26)
            };

            Panel kirmiziCizgi = new Panel
            {
                BackColor = ThemeHelper.Kirmizi,
                Location = new Point(20, 48),
                Size = new Size(60, 3)
            };

            _lblModBilgi = new Label
            {
                Text = "Yeni bakım hizmeti oluşturuluyor.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 58),
                Size = new Size(295, 20)
            };

            Label lblAd = EtiketOlustur("Hizmet Adı *", 20, 88);
            _txtHizmetAdi = new TextBox
            {
                Location = new Point(20, 110),
                Size = new Size(295, 28),
                MaxLength = 100,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSure = EtiketOlustur("Tahmini Süre (Dakika) *", 20, 150);
            _txtSure = new TextBox
            {
                Location = new Point(20, 172),
                Size = new Size(295, 28),
                MaxLength = 4,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtSure.KeyPress += UiHelper.SadeceRakamGirisi;

            Label lblUcret = EtiketOlustur("Tahmini Ücret (TL) *", 20, 212);
            _txtUcret = new TextBox
            {
                Location = new Point(20, 234),
                Size = new Size(295, 28),
                MaxLength = 12,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtUcret.KeyPress += UiHelper.OndalikSayiGirisi;

            _btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 286),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilKirmiziButon(_btnEkle);
            _btnEkle.Click += BtnEkle_Click;

            _btnGuncelle = new Button
            {
                Text = "Güncelle",
                Location = new Point(173, 286),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilSiyahButon(_btnGuncelle);
            _btnGuncelle.Click += BtnGuncelle_Click;

            _btnSil = new Button
            {
                Text = "Sil",
                Location = new Point(20, 334),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilBeyazButon(_btnSil);
            _btnSil.ForeColor = ThemeHelper.Kirmizi;
            _btnSil.Click += BtnSil_Click;

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(173, 334),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilBeyazButon(_btnTemizle);
            _btnTemizle.Click += delegate { FormuTemizle(); };

            Label lblIpucu = new Label
            {
                Text = "İpucu: Aktif randevularda kullanılan hizmetler güvenlik nedeniyle silinemez.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 390),
                Size = new Size(295, 40)
            };

            solPanel.Controls.AddRange(new Control[]
            {
                _lblFormBaslik, kirmiziCizgi, _lblModBilgi,
                lblAd, _txtHizmetAdi,
                lblSure, _txtSure,
                lblUcret, _txtUcret,
                _btnEkle, _btnGuncelle, _btnSil, _btnTemizle,
                lblIpucu
            });

            // Ara boşluk
            Panel bosluk = new Panel
            {
                Dock = DockStyle.Left,
                Width = 16,
                BackColor = ThemeHelper.ArkaPlan
            };

            // Sağ panel (Liste alanı)
            Panel sagPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.Beyaz
            };
            KenarlikCiz(sagPanel);

            Panel ustBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = ThemeHelper.Beyaz,
                Padding = new Padding(16, 12, 16, 10)
            };

            Label lblListeBaslik = new Label
            {
                Text = "Bakım Hizmetleri ve Fiyat Listesi",
                Font = ThemeHelper.FontAltBaslik,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(16, 18),
                AutoSize = true
            };

            _btnYenile = new Button
            {
                Text = "Yenile",
                Size = new Size(80, 32),
                Dock = DockStyle.Right
            };
            ThemeHelper.StilBeyazButon(_btnYenile);
            _btnYenile.Click += delegate { Listele(); };

            ustBar.Controls.Add(lblListeBaslik);
            ustBar.Controls.Add(_btnYenile);

            Panel altBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                BackColor = Color.FromArgb(250, 250, 250)
            };

            _lblKayitSayisi = new Label
            {
                Text = "Toplam 0 hizmet",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(16, 10),
                AutoSize = true
            };
            altBar.Controls.Add(_lblKayitSayisi);

            Panel tabloKapsayici = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 0, 16, 8),
                BackColor = ThemeHelper.Beyaz
            };

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false
            };
            ThemeHelper.StilTablo(_grid);
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "No",
                FillWeight = 40
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "HizmetAdi",
                HeaderText = "Hizmet Adı",
                FillWeight = 210
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TahminiSureDk",
                HeaderText = "Tahmini Süre (dk)",
                FillWeight = 100
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TahminiUcret",
                HeaderText = "Tahmini Ücret (TL)",
                FillWeight = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
            _grid.CellClick += Grid_CellClick;
            tabloKapsayici.Controls.Add(_grid);

            sagPanel.Controls.Add(tabloKapsayici);
            sagPanel.Controls.Add(altBar);
            sagPanel.Controls.Add(ustBar);

            Controls.Add(sagPanel);
            Controls.Add(bosluk);
            Controls.Add(solPanel);
        }

        private void Listele()
        {
            try
            {
                List<Hizmet> liste = _hizmetService.TumunuGetir();
                _grid.DataSource = null;
                _grid.DataSource = liste;
                _grid.ClearSelection();
                _lblKayitSayisi.Text = "Toplam " + liste.Count + " hizmet";
            }
            catch (Exception ex)
            {
                _grid.DataSource = new List<Hizmet>();
                _lblKayitSayisi.Text = "Bağlantı kurulamadı";
                UiHelper.HataGoster("Hizmetler yüklenirken hata oluştu:\n" + ex.Message);
            }
        }

        private Hizmet FormdanHizmetOku(out string hataMesaji)
        {
            hataMesaji = string.Empty;

            int sure = 0;
            if (!int.TryParse(_txtSure.Text.Trim(), out sure))
            {
                hataMesaji = "Lütfen geçerli bir tahmini süre girin (Örn: 60).";
                return null;
            }

            decimal ucret = 0m;
            string hamUcret = _txtUcret.Text.Trim().Replace(",", ".");
            if (!decimal.TryParse(hamUcret, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out ucret))
            {
                hataMesaji = "Lütfen geçerli bir ücret girin (Örn: 1500 veya 1500,50).";
                return null;
            }

            return new Hizmet
            {
                Id = _seciliId,
                HizmetAdi = _txtHizmetAdi.Text,
                TahminiSureDk = sure,
                TahminiUcret = ucret
            };
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            string okumaHata;
            Hizmet yeni = FormdanHizmetOku(out okumaHata);
            if (yeni == null)
            {
                UiHelper.UyariGoster(okumaHata);
                return;
            }

            string hata;
            int yeniId = _hizmetService.Ekle(yeni, out hata);
            if (yeniId > 0)
            {
                UiHelper.BilgiGoster("Hizmet başarıyla eklendi.");
                FormuTemizle();
                Listele();
            }
            else
            {
                UiHelper.UyariGoster(hata);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliId <= 0)
            {
                UiHelper.UyariGoster("Lütfen tablodan güncellenecek hizmeti seçin.");
                return;
            }

            string okumaHata;
            Hizmet guncel = FormdanHizmetOku(out okumaHata);
            if (guncel == null)
            {
                UiHelper.UyariGoster(okumaHata);
                return;
            }

            string hata;
            if (_hizmetService.Guncelle(guncel, out hata))
            {
                UiHelper.BilgiGoster("Hizmet bilgileri güncellendi.");
                FormuTemizle();
                Listele();
            }
            else
            {
                UiHelper.UyariGoster(hata);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId <= 0)
            {
                UiHelper.UyariGoster("Lütfen tablodan silinecek hizmeti seçin.");
                return;
            }

            if (!UiHelper.OnayAl("Seçili hizmeti silmek istediğinize emin misiniz?"))
            {
                return;
            }

            string hata;
            if (_hizmetService.Sil(_seciliId, out hata))
            {
                UiHelper.BilgiGoster("Hizmet silindi.");
                FormuTemizle();
                Listele();
            }
            else
            {
                UiHelper.HataGoster(hata);
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _grid.Rows.Count)
            {
                return;
            }

            Hizmet secili = _grid.Rows[e.RowIndex].DataBoundItem as Hizmet;
            if (secili == null)
            {
                return;
            }

            _seciliId = secili.Id;
            _txtHizmetAdi.Text = secili.HizmetAdi;
            _txtSure.Text = secili.TahminiSureDk.ToString();
            _txtUcret.Text = secili.TahminiUcret.ToString("0.##");

            _lblFormBaslik.Text = "Hizmet Düzenle (#" + secili.Id + ")";
            _lblModBilgi.Text = "Seçili hizmet: " + secili.HizmetAdi;
            _btnEkle.Enabled = false;
            _btnGuncelle.Enabled = true;
            _btnSil.Enabled = true;
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            _txtHizmetAdi.Text = string.Empty;
            _txtSure.Text = "60";
            _txtUcret.Text = "0";

            _lblFormBaslik.Text = "Yeni Hizmet";
            _lblModBilgi.Text = "Yeni bakım hizmeti oluşturuluyor.";
            _btnEkle.Enabled = true;
            _btnGuncelle.Enabled = false;
            _btnSil.Enabled = false;

            if (_grid != null)
            {
                _grid.ClearSelection();
            }
        }

        private Label EtiketOlustur(string metin, int x, int y)
        {
            return new Label
            {
                Text = metin,
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(x, y),
                AutoSize = true
            };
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