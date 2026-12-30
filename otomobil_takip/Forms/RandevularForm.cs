using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using otomobil_takip.Models;
using otomobil_takip.Services;
using otomobil_takip.Utils;

namespace otomobil_takip.Forms
{
    public class RandevularForm : Form
    {
        private readonly RandevuService _randevuService;
        private readonly AracService _aracService;
        private readonly HizmetService _hizmetService;
        private int _seciliId = 0;

        private Label _lblFormBaslik;
        private Label _lblModBilgi;
        private ComboBox _cmbArac;
        private ComboBox _cmbHizmet;
        private DateTimePicker _dtpTarih;
        private ComboBox _cmbSaat;
        private ComboBox _cmbDurum;
        private TextBox _txtSikayet;
        private Button _btnEkle;
        private Button _btnGuncelle;
        private Button _btnSil;
        private Button _btnTemizle;

        private TextBox _txtAra;
        private ComboBox _cmbDurumFiltre;
        private DateTimePicker _dtpFiltreTarih;
        private Button _btnFiltrele;
        private Button _btnBugun;
        private Button _btnTumunuGoster;
        private DataGridView _grid;
        private Label _lblKayitSayisi;
        private Button _btnIslemeAl;
        private Button _btnTamamla;
        private Button _btnIptalEt;

        public RandevularForm()
        {
            _randevuService = new RandevuService();
            _aracService = new AracService();
            _hizmetService = new HizmetService();
            ArayuzuOlustur();
            VerileriYenile();
            FormuTemizle();
        }

        public void VerileriYenile()
        {
            int seciliAracId = 0;
            Arac mevcutArac = _cmbArac.SelectedItem as Arac;
            if (mevcutArac != null)
            {
                seciliAracId = mevcutArac.Id;
            }

            int seciliHizmetId = 0;
            Hizmet mevcutHizmet = _cmbHizmet.SelectedItem as Hizmet;
            if (mevcutHizmet != null)
            {
                seciliHizmetId = mevcutHizmet.Id;
            }

            SecenekleriYukle(seciliAracId, seciliHizmetId);
            Listele();
        }

        private void ArayuzuOlustur()
        {
            Text = "Randevu Yönetimi";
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
                Text = "Yeni Randevu",
                Font = ThemeHelper.FontAltBaslik,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(20, 16),
                Size = new Size(295, 26)
            };

            Panel kirmiziCizgi = new Panel
            {
                BackColor = ThemeHelper.Kirmizi,
                Location = new Point(20, 44),
                Size = new Size(60, 3)
            };

            _lblModBilgi = new Label
            {
                Text = "Yeni randevu kaydı oluşturuluyor.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 52),
                Size = new Size(295, 18)
            };

            Label lblArac = EtiketOlustur("Araç Seçimi *", 20, 78);
            _cmbArac = new ComboBox
            {
                Location = new Point(20, 99),
                Size = new Size(295, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = ThemeHelper.FontNormal
            };

            Label lblHizmet = EtiketOlustur("Yapılacak Hizmet *", 20, 136);
            _cmbHizmet = new ComboBox
            {
                Location = new Point(20, 157),
                Size = new Size(295, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = ThemeHelper.FontNormal
            };

            Label lblTarih = EtiketOlustur("Tarih *", 20, 194);
            _dtpTarih = new DateTimePicker
            {
                Location = new Point(20, 215),
                Size = new Size(165, 28),
                Format = DateTimePickerFormat.Short,
                Font = ThemeHelper.FontNormal
            };

            Label lblSaat = EtiketOlustur("Saat *", 198, 194);
            _cmbSaat = new ComboBox
            {
                Location = new Point(198, 215),
                Size = new Size(117, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = ThemeHelper.FontNormal
            };
            SaatListesiniDoldur();

            Label lblDurum = EtiketOlustur("Durum *", 20, 252);
            _cmbDurum = new ComboBox
            {
                Location = new Point(20, 273),
                Size = new Size(295, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = ThemeHelper.FontNormal
            };
            _cmbDurum.Items.AddRange(new object[] { "Bekliyor", "İşlemde", "Tamamlandı", "İptal" });

            Label lblSikayet = EtiketOlustur("Şikayet / Açıklama (İsteğe bağlı)", 20, 310);
            _txtSikayet = new TextBox
            {
                Location = new Point(20, 331),
                Size = new Size(295, 86),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 1000,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            _btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 432),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilKirmiziButon(_btnEkle);
            _btnEkle.Click += BtnEkle_Click;

            _btnGuncelle = new Button
            {
                Text = "Güncelle",
                Location = new Point(173, 432),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilSiyahButon(_btnGuncelle);
            _btnGuncelle.Click += BtnGuncelle_Click;

            _btnSil = new Button
            {
                Text = "Sil",
                Location = new Point(20, 480),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilBeyazButon(_btnSil);
            _btnSil.ForeColor = ThemeHelper.Kirmizi;
            _btnSil.Click += BtnSil_Click;

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(173, 480),
                Size = new Size(142, 38)
            };
            ThemeHelper.StilBeyazButon(_btnTemizle);
            _btnTemizle.Click += delegate { FormuTemizle(); };

            Label lblIpucu = new Label
            {
                Text = "Not: Çakışmayı önlemek için aynı saatten 30 dk öncesi ve sonrası doluluk kontrolü yapılır.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 530),
                Size = new Size(295, 38)
            };

            solPanel.Controls.AddRange(new Control[]
            {
                _lblFormBaslik, kirmiziCizgi, _lblModBilgi,
                lblArac, _cmbArac,
                lblHizmet, _cmbHizmet,
                lblTarih, _dtpTarih,
                lblSaat, _cmbSaat,
                lblDurum, _cmbDurum,
                lblSikayet, _txtSikayet,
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

            // Sağ panel (Liste ve filtre alanı)
            Panel sagPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeHelper.Beyaz
            };
            KenarlikCiz(sagPanel);

            Panel ustBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = ThemeHelper.Beyaz
            };

            Label lblListeBaslik = new Label
            {
                Text = "Randevu Listesi",
                Font = ThemeHelper.FontAltBaslik,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(16, 14),
                AutoSize = true
            };

            _btnTumunuGoster = new Button
            {
                Text = "Tümünü Göster",
                Size = new Size(116, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(470, 11)
            };
            ThemeHelper.StilBeyazButon(_btnTumunuGoster);
            _btnTumunuGoster.Click += delegate
            {
                _txtAra.Text = string.Empty;
                _cmbDurumFiltre.SelectedIndex = 0;
                _dtpFiltreTarih.Checked = false;
                Listele();
            };

            Label lblAraEtiket = new Label
            {
                Text = "Plaka / Müşteri / Tel",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(16, 44),
                AutoSize = true
            };
            _txtAra = new TextBox
            {
                Location = new Point(16, 61),
                Size = new Size(160, 26),
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtAra.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    Listele();
                }
            };

            Label lblDurumFiltreEtiket = new Label
            {
                Text = "Durum",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(184, 44),
                AutoSize = true
            };
            _cmbDurumFiltre = new ComboBox
            {
                Location = new Point(184, 60),
                Size = new Size(110, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = ThemeHelper.FontNormal
            };
            _cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Bekliyor", "İşlemde", "Tamamlandı", "İptal" });
            _cmbDurumFiltre.SelectedIndex = 0;
            _cmbDurumFiltre.SelectedIndexChanged += delegate { Listele(); };

            Label lblTarihFiltreEtiket = new Label
            {
                Text = "Tarih Filtresi (Kutuyu işaretle)",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(302, 44),
                AutoSize = true
            };
            _dtpFiltreTarih = new DateTimePicker
            {
                Location = new Point(302, 60),
                Size = new Size(138, 26),
                Format = DateTimePickerFormat.Short,
                ShowCheckBox = true,
                Checked = false,
                Font = ThemeHelper.FontNormal
            };

            _btnFiltrele = new Button
            {
                Text = "Filtrele",
                Location = new Point(448, 58),
                Size = new Size(70, 28)
            };
            ThemeHelper.StilSiyahButon(_btnFiltrele);
            _btnFiltrele.Click += delegate { Listele(); };

            _btnBugun = new Button
            {
                Text = "Bugün",
                Location = new Point(525, 58),
                Size = new Size(64, 28)
            };
            ThemeHelper.StilKirmiziButon(_btnBugun);
            _btnBugun.Click += delegate
            {
                _dtpFiltreTarih.Value = DateTime.Today;
                _dtpFiltreTarih.Checked = true;
                Listele();
            };

            ustBar.Controls.AddRange(new Control[]
            {
                lblListeBaslik, _btnTumunuGoster,
                lblAraEtiket, _txtAra,
                lblDurumFiltreEtiket, _cmbDurumFiltre,
                lblTarihFiltreEtiket, _dtpFiltreTarih,
                _btnFiltrele, _btnBugun
            });
            ustBar.Resize += delegate
            {
                _btnTumunuGoster.Left = Math.Max(200, ustBar.ClientSize.Width - _btnTumunuGoster.Width - 16);
            };

            // Alt bar (Hızlı durum güncelleme ve kayıt sayısı)
            Panel altBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.FromArgb(250, 250, 250)
            };

            _lblKayitSayisi = new Label
            {
                Text = "Toplam 0 randevu",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(16, 15),
                AutoSize = true
            };

            _btnIptalEt = new Button
            {
                Text = "İptal Et",
                Size = new Size(78, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(500, 8)
            };
            ThemeHelper.StilBeyazButon(_btnIptalEt);
            _btnIptalEt.ForeColor = ThemeHelper.Kirmizi;
            _btnIptalEt.Click += delegate { HizliDurumDegistir("Iptal", "İptal"); };

            _btnTamamla = new Button
            {
                Text = "Tamamlandı",
                Size = new Size(98, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(394, 8)
            };
            ThemeHelper.StilKirmiziButon(_btnTamamla);
            _btnTamamla.Click += delegate { HizliDurumDegistir("Tamamlandi", "Tamamlandı"); };

            _btnIslemeAl = new Button
            {
                Text = "İşleme Al",
                Size = new Size(88, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(298, 8)
            };
            ThemeHelper.StilSiyahButon(_btnIslemeAl);
            _btnIslemeAl.Click += delegate { HizliDurumDegistir("Islemde", "İşlemde"); };

            altBar.Controls.AddRange(new Control[]
            {
                _lblKayitSayisi, _btnIslemeAl, _btnTamamla, _btnIptalEt
            });
            altBar.Resize += delegate
            {
                int sag = altBar.ClientSize.Width - 16;
                _btnIptalEt.Left = sag - _btnIptalEt.Width;
                _btnTamamla.Left = _btnIptalEt.Left - _btnTamamla.Width - 8;
                _btnIslemeAl.Left = _btnTamamla.Left - _btnIslemeAl.Width - 8;
            };

            // Tablo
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
                FillWeight = 32
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RandevuTarihi",
                HeaderText = "Tarih / Saat",
                FillWeight = 105,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" }
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Plaka",
                HeaderText = "Plaka",
                FillWeight = 82
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MusteriAdi",
                HeaderText = "Müşteri",
                FillWeight = 105
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telefon",
                HeaderText = "Telefon",
                FillWeight = 88
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "HizmetAdi",
                HeaderText = "Hizmet",
                FillWeight = 115
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Durum",
                HeaderText = "Durum",
                FillWeight = 76
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SikayetAciklama",
                HeaderText = "Şikayet / Not",
                FillWeight = 115
            });
            _grid.CellClick += Grid_CellClick;
            _grid.CellFormatting += Grid_CellFormatting;
            tabloKapsayici.Controls.Add(_grid);

            sagPanel.Controls.Add(tabloKapsayici);
            sagPanel.Controls.Add(altBar);
            sagPanel.Controls.Add(ustBar);

            Controls.Add(sagPanel);
            Controls.Add(bosluk);
            Controls.Add(solPanel);
        }

        private void SaatListesiniDoldur()
        {
            _cmbSaat.Items.Clear();
            for (int saat = 8; saat <= 19; saat++)
            {
                _cmbSaat.Items.Add(saat.ToString("00") + ":00");
                if (saat < 19)
                {
                    _cmbSaat.Items.Add(saat.ToString("00") + ":30");
                }
            }
            if (_cmbSaat.Items.Count > 2)
            {
                _cmbSaat.SelectedIndex = 2; // 09:00
            }
        }

        private void SecenekleriYukle(int seciliAracId, int seciliHizmetId)
        {
            try
            {
                List<Arac> araclar = _aracService.TumunuGetir();
                _cmbArac.DataSource = null;
                _cmbArac.DisplayMember = "PlakaOzet";
                _cmbArac.ValueMember = "Id";
                _cmbArac.DataSource = araclar;

                if (seciliAracId > 0)
                {
                    AracSec(seciliAracId);
                }
                else if (_cmbArac.Items.Count > 0)
                {
                    _cmbArac.SelectedIndex = 0;
                }

                List<Hizmet> hizmetler = _hizmetService.TumunuGetir();
                _cmbHizmet.DataSource = null;
                _cmbHizmet.DisplayMember = "HizmetOzet";
                _cmbHizmet.ValueMember = "Id";
                _cmbHizmet.DataSource = hizmetler;

                if (seciliHizmetId > 0)
                {
                    HizmetSec(seciliHizmetId);
                }
                else if (_cmbHizmet.Items.Count > 0)
                {
                    _cmbHizmet.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                UiHelper.HataGoster("Araç veya hizmet listesi yüklenirken hata oluştu:\n" + ex.Message);
            }
        }

        private void Listele()
        {
            if (_grid == null)
            {
                return;
            }

            try
            {
                string arama = _txtAra.Text;
                string durum = _cmbDurumFiltre.SelectedItem != null
                    ? UiHelper.DurumKodu(_cmbDurumFiltre.SelectedItem.ToString())
                    : "Tümü";
                DateTime? baslangic = _dtpFiltreTarih.Checked ? (DateTime?)_dtpFiltreTarih.Value.Date : null;
                DateTime? bitis = _dtpFiltreTarih.Checked ? (DateTime?)_dtpFiltreTarih.Value.Date : null;

                List<Randevu> liste = _randevuService.Filtrele(arama, durum, baslangic, bitis);
                _grid.DataSource = null;
                _grid.DataSource = liste;
                _grid.ClearSelection();
                _lblKayitSayisi.Text = "Toplam " + liste.Count + " randevu";
            }
            catch (Exception ex)
            {
                _grid.DataSource = new List<Randevu>();
                _lblKayitSayisi.Text = "Bağlantı kurulamadı";
                UiHelper.HataGoster("Randevular yüklenirken hata oluştu:\n" + ex.Message);
            }
        }

        private Randevu FormdanRandevuOku(out string hataMesaji)
        {
            hataMesaji = string.Empty;

            Arac seciliArac = _cmbArac.SelectedItem as Arac;
            if (seciliArac == null)
            {
                hataMesaji = "Önce 'Müşteriler' ve 'Araçlar' bölümünden en az bir araç kaydedip seçin.";
                return null;
            }

            Hizmet seciliHizmet = _cmbHizmet.SelectedItem as Hizmet;
            if (seciliHizmet == null)
            {
                hataMesaji = "Önce 'Hizmetler' bölümünden en az bir hizmet kaydedip seçin.";
                return null;
            }

            int saat = 9;
            int dakika = 0;
            if (_cmbSaat.SelectedItem != null)
            {
                string[] parcalar = _cmbSaat.SelectedItem.ToString().Split(':');
                if (parcalar.Length == 2)
                {
                    int.TryParse(parcalar[0], out saat);
                    int.TryParse(parcalar[1], out dakika);
                }
            }

            DateTime randevuTarihi = _dtpTarih.Value.Date.AddHours(saat).AddMinutes(dakika);
            string durum = _cmbDurum.SelectedItem != null
                ? UiHelper.DurumKodu(_cmbDurum.SelectedItem.ToString())
                : "Bekliyor";

            return new Randevu
            {
                Id = _seciliId,
                AracId = seciliArac.Id,
                HizmetId = seciliHizmet.Id,
                RandevuTarihi = randevuTarihi,
                Durum = durum,
                SikayetAciklama = _txtSikayet.Text
            };
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            string okumaHata;
            Randevu yeni = FormdanRandevuOku(out okumaHata);
            if (yeni == null)
            {
                UiHelper.UyariGoster(okumaHata);
                return;
            }

            string hata;
            int yeniId = _randevuService.Ekle(yeni, out hata);
            if (yeniId > 0)
            {
                UiHelper.BilgiGoster("Randevu başarıyla oluşturuldu.");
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
                UiHelper.UyariGoster("Lütfen tablodan güncellenecek randevuyu seçin.");
                return;
            }

            string okumaHata;
            Randevu guncel = FormdanRandevuOku(out okumaHata);
            if (guncel == null)
            {
                UiHelper.UyariGoster(okumaHata);
                return;
            }

            string hata;
            if (_randevuService.Guncelle(guncel, out hata))
            {
                UiHelper.BilgiGoster("Randevu bilgileri güncellendi.");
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
                UiHelper.UyariGoster("Lütfen tablodan silinecek randevuyu seçin.");
                return;
            }

            if (!UiHelper.OnayAl("Seçili randevuyu kalıcı olarak silmek istediğinize emin misiniz?"))
            {
                return;
            }

            string hata;
            if (_randevuService.Sil(_seciliId, out hata))
            {
                UiHelper.BilgiGoster("Randevu silindi.");
                FormuTemizle();
                Listele();
            }
            else
            {
                UiHelper.HataGoster(hata);
            }
        }

        private void HizliDurumDegistir(string yeniDurumKodu, string etiket)
        {
            if (_seciliId <= 0)
            {
                UiHelper.UyariGoster("Durum değiştirmek için önce tablodan bir randevu seçin.");
                return;
            }

            string hata;
            if (_randevuService.DurumGuncelle(_seciliId, yeniDurumKodu, out hata))
            {
                UiHelper.BilgiGoster("Randevu durumu '" + etiket + "' olarak güncellendi.");
                FormuTemizle();
                Listele();
            }
            else
            {
                UiHelper.UyariGoster(hata);
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _grid.Rows.Count)
            {
                return;
            }

            Randevu secili = _grid.Rows[e.RowIndex].DataBoundItem as Randevu;
            if (secili == null)
            {
                return;
            }

            _seciliId = secili.Id;
            AracSec(secili.AracId);
            HizmetSec(secili.HizmetId);
            _dtpTarih.Value = secili.RandevuTarihi.Date;

            string saatStr = secili.RandevuTarihi.ToString("HH:mm");
            if (!_cmbSaat.Items.Contains(saatStr))
            {
                _cmbSaat.Items.Add(saatStr);
            }
            _cmbSaat.SelectedItem = saatStr;

            _cmbDurum.SelectedItem = UiHelper.DurumGosterim(secili.Durum);
            _txtSikayet.Text = secili.SikayetAciklama;

            _lblFormBaslik.Text = "Randevu Düzenle (#" + secili.Id + ")";
            _lblModBilgi.Text = secili.Plaka + " - " + secili.MusteriAdi;
            _btnEkle.Enabled = false;
            _btnGuncelle.Enabled = true;
            _btnSil.Enabled = true;
            _btnIslemeAl.Enabled = true;
            _btnTamamla.Enabled = true;
            _btnIptalEt.Enabled = true;
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (_grid.Columns[e.ColumnIndex].DataPropertyName == "Durum" && e.Value != null)
            {
                string hamDurum = e.Value.ToString();
                e.Value = UiHelper.DurumGosterim(hamDurum);
                e.CellStyle.BackColor = ThemeHelper.DurumArkaPlanRengi(hamDurum);
                e.CellStyle.ForeColor = ThemeHelper.DurumYaziRengi(hamDurum);
                e.CellStyle.Font = ThemeHelper.FontKalin;
                e.FormattingApplied = true;
            }
        }

        private void AracSec(int aracId)
        {
            for (int i = 0; i < _cmbArac.Items.Count; i++)
            {
                Arac a = _cmbArac.Items[i] as Arac;
                if (a != null && a.Id == aracId)
                {
                    _cmbArac.SelectedIndex = i;
                    return;
                }
            }
        }

        private void HizmetSec(int hizmetId)
        {
            for (int i = 0; i < _cmbHizmet.Items.Count; i++)
            {
                Hizmet h = _cmbHizmet.Items[i] as Hizmet;
                if (h != null && h.Id == hizmetId)
                {
                    _cmbHizmet.SelectedIndex = i;
                    return;
                }
            }
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            _dtpTarih.Value = DateTime.Today;
            SaatListesiniDoldur();
            _cmbDurum.SelectedIndex = 0;
            _txtSikayet.Text = string.Empty;

            if (_cmbArac.Items.Count > 0)
            {
                _cmbArac.SelectedIndex = 0;
            }
            if (_cmbHizmet.Items.Count > 0)
            {
                _cmbHizmet.SelectedIndex = 0;
            }

            _lblFormBaslik.Text = "Yeni Randevu";
            _lblModBilgi.Text = "Yeni randevu kaydı oluşturuluyor.";
            _btnEkle.Enabled = true;
            _btnGuncelle.Enabled = false;
            _btnSil.Enabled = false;
            _btnIslemeAl.Enabled = false;
            _btnTamamla.Enabled = false;
            _btnIptalEt.Enabled = false;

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