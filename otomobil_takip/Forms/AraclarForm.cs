using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using otomobil_takip.Models;
using otomobil_takip.Services;
using otomobil_takip.Utils;

namespace otomobil_takip.Forms
{
    public class AraclarForm : Form
    {
        private readonly AracService _aracService;
        private readonly MusteriService _musteriService;
        private int _seciliId = 0;

        private Label _lblFormBaslik;
        private Label _lblModBilgi;
        private ComboBox _cmbMusteri;
        private TextBox _txtPlaka;
        private TextBox _txtMarka;
        private TextBox _txtModel;
        private TextBox _txtYil;
        private TextBox _txtKm;
        private Button _btnEkle;
        private Button _btnGuncelle;
        private Button _btnSil;
        private Button _btnTemizle;

        private TextBox _txtAra;
        private Button _btnAra;
        private Button _btnYenile;
        private DataGridView _grid;
        private Label _lblKayitSayisi;

        public AraclarForm()
        {
            _aracService = new AracService();
            _musteriService = new MusteriService();
            ArayuzuOlustur();
            VerileriYenile();
            FormuTemizle();
        }

        public void VerileriYenile()
        {
            int seciliMusteriId = 0;
            Musteri mevcut = _cmbMusteri.SelectedItem as Musteri;
            if (mevcut != null)
            {
                seciliMusteriId = mevcut.Id;
            }

            MusterileriYukle(seciliMusteriId);
            Listele(_txtAra != null ? _txtAra.Text : string.Empty);
        }

        private void ArayuzuOlustur()
        {
            Text = "Araç Yönetimi";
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
                Text = "Yeni Araç",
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
                Text = "Yeni araç kaydı oluşturuluyor.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 58),
                Size = new Size(295, 20)
            };

            Label lblMusteri = EtiketOlustur("Araç Sahibi (Müşteri) *", 20, 86);
            _cmbMusteri = new ComboBox
            {
                Location = new Point(20, 108),
                Size = new Size(295, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = ThemeHelper.FontNormal
            };

            Label lblPlaka = EtiketOlustur("Plaka * (Örn: 55 ABC 123)", 20, 146);
            _txtPlaka = new TextBox
            {
                Location = new Point(20, 168),
                Size = new Size(295, 28),
                MaxLength = 15,
                CharacterCasing = CharacterCasing.Upper,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblMarka = EtiketOlustur("Marka *", 20, 206);
            _txtMarka = new TextBox
            {
                Location = new Point(20, 228),
                Size = new Size(295, 28),
                MaxLength = 50,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblModel = EtiketOlustur("Model *", 20, 266);
            _txtModel = new TextBox
            {
                Location = new Point(20, 288),
                Size = new Size(295, 28),
                MaxLength = 50,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblYil = EtiketOlustur("Model Yılı", 20, 326);
            _txtYil = new TextBox
            {
                Location = new Point(20, 348),
                Size = new Size(140, 28),
                MaxLength = 4,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtYil.KeyPress += UiHelper.SadeceRakamGirisi;

            Label lblKm = EtiketOlustur("Kilometre", 173, 326);
            _txtKm = new TextBox
            {
                Location = new Point(173, 348),
                Size = new Size(142, 28),
                MaxLength = 9,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtKm.KeyPress += UiHelper.SadeceRakamGirisi;

            _btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 396),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilKirmiziButon(_btnEkle);
            _btnEkle.Click += BtnEkle_Click;

            _btnGuncelle = new Button
            {
                Text = "Güncelle",
                Location = new Point(173, 396),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilSiyahButon(_btnGuncelle);
            _btnGuncelle.Click += BtnGuncelle_Click;

            _btnSil = new Button
            {
                Text = "Sil",
                Location = new Point(20, 444),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilBeyazButon(_btnSil);
            _btnSil.ForeColor = ThemeHelper.Kirmizi;
            _btnSil.Click += BtnSil_Click;

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(173, 444),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilBeyazButon(_btnTemizle);
            _btnTemizle.Click += delegate { FormuTemizle(); };

            Label lblIpucu = new Label
            {
                Text = "İpucu: Araç eklemeden önce 'Müşteriler' bölümünden araç sahibini kaydedin.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 496),
                Size = new Size(295, 40)
            };

            solPanel.Controls.AddRange(new Control[]
            {
                _lblFormBaslik, kirmiziCizgi, _lblModBilgi,
                lblMusteri, _cmbMusteri,
                lblPlaka, _txtPlaka,
                lblMarka, _txtMarka,
                lblModel, _txtModel,
                lblYil, _txtYil,
                lblKm, _txtKm,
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
                Text = "Kayıtlı Araçlar",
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
                VerileriYenile();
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
                Text = "Toplam 0 araç",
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
                DataPropertyName = "Plaka",
                HeaderText = "Plaka",
                FillWeight = 90
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Marka",
                HeaderText = "Marka",
                FillWeight = 85
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Model",
                HeaderText = "Model",
                FillWeight = 90
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Yil",
                HeaderText = "Yıl",
                FillWeight = 55
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Kilometre",
                HeaderText = "KM",
                FillWeight = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MusteriAdi",
                HeaderText = "Araç Sahibi",
                FillWeight = 125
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

        private void MusterileriYukle(int secilecekId)
        {
            try
            {
                List<Musteri> musteriler = _musteriService.TumunuGetir();
                _cmbMusteri.DataSource = null;
                _cmbMusteri.DataSource = musteriler;
                _cmbMusteri.ValueMember = "Id";

                if (secilecekId > 0)
                {
                    MusteriSec(secilecekId);
                }
                else if (_cmbMusteri.Items.Count > 0)
                {
                    _cmbMusteri.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                UiHelper.HataGoster("Müşteri listesi yüklenirken hata oluştu:\n" + ex.Message);
            }
        }

        private void Listele(string aramaMetni)
        {
            try
            {
                List<Arac> liste = string.IsNullOrWhiteSpace(aramaMetni)
                    ? _aracService.TumunuGetir()
                    : _aracService.Ara(aramaMetni);

                _grid.DataSource = null;
                _grid.DataSource = liste;
                _grid.ClearSelection();
                _lblKayitSayisi.Text = "Toplam " + liste.Count + " araç";
            }
            catch (Exception ex)
            {
                _grid.DataSource = new List<Arac>();
                _lblKayitSayisi.Text = "Bağlantı kurulamadı";
                UiHelper.HataGoster("Araçlar yüklenirken hata oluştu:\n" + ex.Message);
            }
        }

        private Arac FormdanAracOku(out string hataMesaji)
        {
            hataMesaji = string.Empty;

            Musteri seciliMusteri = _cmbMusteri.SelectedItem as Musteri;
            if (seciliMusteri == null)
            {
                hataMesaji = "Önce 'Müşteriler' bölümünden en az bir müşteri ekleyip seçin.";
                return null;
            }

            int yil = 0;
            if (!string.IsNullOrWhiteSpace(_txtYil.Text) && !int.TryParse(_txtYil.Text.Trim(), out yil))
            {
                hataMesaji = "Model yılı sadece rakamlardan oluşmalıdır (Örn: 2018).";
                return null;
            }

            int km = 0;
            if (!string.IsNullOrWhiteSpace(_txtKm.Text) && !int.TryParse(_txtKm.Text.Trim(), out km))
            {
                hataMesaji = "Kilometre sadece rakamlardan oluşmalıdır.";
                return null;
            }

            return new Arac
            {
                Id = _seciliId,
                MusteriId = seciliMusteri.Id,
                Plaka = _txtPlaka.Text,
                Marka = _txtMarka.Text,
                Model = _txtModel.Text,
                Yil = yil,
                Kilometre = km
            };
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            string okumaHata;
            Arac yeni = FormdanAracOku(out okumaHata);
            if (yeni == null)
            {
                UiHelper.UyariGoster(okumaHata);
                return;
            }

            string hata;
            int yeniId = _aracService.Ekle(yeni, out hata);
            if (yeniId > 0)
            {
                UiHelper.BilgiGoster("Araç başarıyla eklendi.");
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
                UiHelper.UyariGoster("Lütfen tablodan güncellenecek aracı seçin.");
                return;
            }

            string okumaHata;
            Arac guncel = FormdanAracOku(out okumaHata);
            if (guncel == null)
            {
                UiHelper.UyariGoster(okumaHata);
                return;
            }

            string hata;
            if (_aracService.Guncelle(guncel, out hata))
            {
                UiHelper.BilgiGoster("Araç bilgileri güncellendi.");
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
                UiHelper.UyariGoster("Lütfen tablodan silinecek aracı seçin.");
                return;
            }

            if (!UiHelper.OnayAl("Seçili aracı silmek istediğinize emin misiniz?\n(Bu araca bağlı randevu kayıtları da etkilenebilir.)"))
            {
                return;
            }

            string hata;
            if (_aracService.Sil(_seciliId, out hata))
            {
                UiHelper.BilgiGoster("Araç silindi.");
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

            Arac secili = _grid.Rows[e.RowIndex].DataBoundItem as Arac;
            if (secili == null)
            {
                return;
            }

            _seciliId = secili.Id;
            MusteriSec(secili.MusteriId);
            _txtPlaka.Text = secili.Plaka;
            _txtMarka.Text = secili.Marka;
            _txtModel.Text = secili.Model;
            _txtYil.Text = secili.Yil > 0 ? secili.Yil.ToString() : string.Empty;
            _txtKm.Text = secili.Kilometre.ToString();

            _lblFormBaslik.Text = "Araç Düzenle (#" + secili.Id + ")";
            _lblModBilgi.Text = "Seçili plaka: " + secili.Plaka;
            _btnEkle.Enabled = false;
            _btnGuncelle.Enabled = true;
            _btnSil.Enabled = true;
        }

        private void MusteriSec(int musteriId)
        {
            for (int i = 0; i < _cmbMusteri.Items.Count; i++)
            {
                Musteri m = _cmbMusteri.Items[i] as Musteri;
                if (m != null && m.Id == musteriId)
                {
                    _cmbMusteri.SelectedIndex = i;
                    return;
                }
            }
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            _txtPlaka.Text = string.Empty;
            _txtMarka.Text = string.Empty;
            _txtModel.Text = string.Empty;
            _txtYil.Text = string.Empty;
            _txtKm.Text = "0";

            if (_cmbMusteri.Items.Count > 0)
            {
                _cmbMusteri.SelectedIndex = 0;
            }

            _lblFormBaslik.Text = "Yeni Araç";
            _lblModBilgi.Text = "Yeni araç kaydı oluşturuluyor.";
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