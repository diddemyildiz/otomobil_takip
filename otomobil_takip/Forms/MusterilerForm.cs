using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using otomobil_takip.Models;
using otomobil_takip.Services;
using otomobil_takip.Utils;

namespace otomobil_takip.Forms
{
    public class MusterilerForm : Form
    {
        private readonly MusteriService _musteriService;
        private int _seciliId = 0;

        private Label _lblFormBaslik;
        private Label _lblModBilgi;
        private TextBox _txtAdSoyad;
        private TextBox _txtTelefon;
        private TextBox _txtNotlar;
        private Button _btnEkle;
        private Button _btnGuncelle;
        private Button _btnSil;
        private Button _btnTemizle;

        private TextBox _txtAra;
        private Button _btnAra;
        private Button _btnYenile;
        private DataGridView _grid;
        private Label _lblKayitSayisi;

        public MusterilerForm()
        {
            _musteriService = new MusteriService();
            ArayuzuOlustur();
            FormuTemizle();
            Listele(string.Empty);
        }

        public void VerileriYenile()
        {
            Listele(_txtAra != null ? _txtAra.Text : string.Empty);
        }

        private void ArayuzuOlustur()
        {
            Text = "Müşteri Yönetimi";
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
                Text = "Yeni Müşteri",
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
                Text = "Yeni müşteri kaydı oluşturuluyor.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 58),
                Size = new Size(295, 20)
            };

            Label lblAd = EtiketOlustur("Ad Soyad *", 20, 88);
            _txtAdSoyad = new TextBox
            {
                Location = new Point(20, 110),
                Size = new Size(295, 28),
                MaxLength = 100,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTel = EtiketOlustur("Telefon * (Örn: 05551234567)", 20, 150);
            _txtTelefon = new TextBox
            {
                Location = new Point(20, 172),
                Size = new Size(295, 28),
                MaxLength = 15,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtTelefon.KeyPress += UiHelper.SadeceRakamGirisi;

            Label lblNot = EtiketOlustur("Notlar (İsteğe bağlı)", 20, 212);
            _txtNotlar = new TextBox
            {
                Location = new Point(20, 234),
                Size = new Size(295, 92),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 255,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            _btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 344),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilKirmiziButon(_btnEkle);
            _btnEkle.Click += BtnEkle_Click;

            _btnGuncelle = new Button
            {
                Text = "Güncelle",
                Location = new Point(173, 344),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilSiyahButon(_btnGuncelle);
            _btnGuncelle.Click += BtnGuncelle_Click;

            _btnSil = new Button
            {
                Text = "Sil",
                Location = new Point(20, 392),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilBeyazButon(_btnSil);
            _btnSil.ForeColor = ThemeHelper.Kirmizi;
            _btnSil.Click += BtnSil_Click;

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(173, 392),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilBeyazButon(_btnTemizle);
            _btnTemizle.Click += delegate { FormuTemizle(); };

            Label lblIpucu = new Label
            {
                Text = "İpucu: Düzenlemek veya silmek için sağdaki tablodan bir müşteriye tıklayın.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 446),
                Size = new Size(295, 40)
            };

            solPanel.Controls.AddRange(new Control[]
            {
                _lblFormBaslik, kirmiziCizgi, _lblModBilgi,
                lblAd, _txtAdSoyad,
                lblTel, _txtTelefon,
                lblNot, _txtNotlar,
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
                Text = "Kayıtlı Müşteriler",
                Font = ThemeHelper.FontAltBaslik,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(16, 18),
                AutoSize = true
            };

            _btnYenile = new Button
            {
                Text = "Yenile",
                Size = new Size(76, 32),
                Dock = DockStyle.Right
            };
            ThemeHelper.StilBeyazButon(_btnYenile);
            _btnYenile.Click += delegate
            {
                _txtAra.Text = string.Empty;
                Listele(string.Empty);
            };

            Panel araBosluk1 = new Panel { Dock = DockStyle.Right, Width = 8 };

            _btnAra = new Button
            {
                Text = "Ara",
                Size = new Size(66, 32),
                Dock = DockStyle.Right
            };
            ThemeHelper.StilSiyahButon(_btnAra);
            _btnAra.Click += delegate { Listele(_txtAra.Text); };

            Panel araBosluk2 = new Panel { Dock = DockStyle.Right, Width = 8 };

            Panel araKutuPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 220,
                Padding = new Padding(0, 4, 0, 0)
            };

            _txtAra = new TextBox
            {
                Width = 220,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtAra.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    Listele(_txtAra.Text);
                }
            };
            araKutuPanel.Controls.Add(_txtAra);

            ustBar.Controls.Add(lblListeBaslik);
            ustBar.Controls.Add(araKutuPanel);
            ustBar.Controls.Add(araBosluk2);
            ustBar.Controls.Add(_btnAra);
            ustBar.Controls.Add(araBosluk1);
            ustBar.Controls.Add(_btnYenile);

            Panel altBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                BackColor = Color.FromArgb(250, 250, 250)
            };

            _lblKayitSayisi = new Label
            {
                Text = "Toplam 0 müşteri",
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
                FillWeight = 35
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AdSoyad",
                HeaderText = "Ad Soyad",
                FillWeight = 135
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telefon",
                HeaderText = "Telefon",
                FillWeight = 100
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Notlar",
                HeaderText = "Notlar",
                FillWeight = 165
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

        private void Listele(string aramaMetni)
        {
            try
            {
                List<Musteri> liste = string.IsNullOrWhiteSpace(aramaMetni)
                    ? _musteriService.TumunuGetir()
                    : _musteriService.Ara(aramaMetni);

                _grid.DataSource = null;
                _grid.DataSource = liste;
                _grid.ClearSelection();
                _lblKayitSayisi.Text = "Toplam " + liste.Count + " müşteri";
            }
            catch (Exception ex)
            {
                _grid.DataSource = new List<Musteri>();
                _lblKayitSayisi.Text = "Bağlantı kurulamadı";
                UiHelper.HataGoster("Müşteriler yüklenirken hata oluştu:\n" + ex.Message +
                    "\n\nXAMPP'ta MySQL'in yeşil (çalışır) durumda olduğundan emin olun.");
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            Musteri yeni = new Musteri
            {
                AdSoyad = _txtAdSoyad.Text,
                Telefon = _txtTelefon.Text,
                Notlar = _txtNotlar.Text
            };

            string hata;
            int yeniId = _musteriService.Ekle(yeni, out hata);
            if (yeniId > 0)
            {
                UiHelper.BilgiGoster("Müşteri başarıyla eklendi.");
                FormuTemizle();
                Listele(_txtAra.Text);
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
                UiHelper.UyariGoster("Lütfen tablodan güncellenecek müşteriyi seçin.");
                return;
            }

            Musteri guncel = new Musteri
            {
                Id = _seciliId,
                AdSoyad = _txtAdSoyad.Text,
                Telefon = _txtTelefon.Text,
                Notlar = _txtNotlar.Text
            };

            string hata;
            if (_musteriService.Guncelle(guncel, out hata))
            {
                UiHelper.BilgiGoster("Müşteri bilgileri güncellendi.");
                FormuTemizle();
                Listele(_txtAra.Text);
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
                UiHelper.UyariGoster("Lütfen tablodan silinecek müşteriyi seçin.");
                return;
            }

            if (!UiHelper.OnayAl("Seçili müşteriyi silmek istediğinize emin misiniz?\n(Müşteriye bağlı araç ve randevu kayıtları da etkilenebilir.)"))
            {
                return;
            }

            string hata;
            if (_musteriService.Sil(_seciliId, out hata))
            {
                UiHelper.BilgiGoster("Müşteri silindi.");
                FormuTemizle();
                Listele(_txtAra.Text);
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

            Musteri secili = _grid.Rows[e.RowIndex].DataBoundItem as Musteri;
            if (secili == null)
            {
                return;
            }

            _seciliId = secili.Id;
            _txtAdSoyad.Text = secili.AdSoyad;
            _txtTelefon.Text = secili.Telefon;
            _txtNotlar.Text = secili.Notlar;

            _lblFormBaslik.Text = "Müşteri Düzenle (#" + secili.Id + ")";
            _lblModBilgi.Text = "Seçili kayıt: " + secili.AdSoyad;
            _btnEkle.Enabled = false;
            _btnGuncelle.Enabled = true;
            _btnSil.Enabled = true;
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            _txtAdSoyad.Text = string.Empty;
            _txtTelefon.Text = string.Empty;
            _txtNotlar.Text = string.Empty;

            _lblFormBaslik.Text = "Yeni Müşteri";
            _lblModBilgi.Text = "Yeni müşteri kaydı oluşturuluyor.";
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