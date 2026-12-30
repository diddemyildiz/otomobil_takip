using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using otomobil_takip.Models;
using otomobil_takip.Services;
using otomobil_takip.Utils;

namespace otomobil_takip.Forms
{
    public class KullanicilarForm : Form
    {
        private readonly KullaniciService _kullaniciService;
        private readonly Kullanici _aktifKullanici;
        private int _seciliId = 0;

        private Label _lblFormBaslik;
        private Label _lblModBilgi;
        private TextBox _txtAdSoyad;
        private TextBox _txtKullaniciAdi;
        private ComboBox _cmbRol;
        private TextBox _txtSifre;
        private TextBox _txtSifreTekrar;
        private ComboBox _cmbSoru;
        private TextBox _txtCevap;
        private Label _lblCevapEtiket;
        private CheckBox _chkAktif;
        private Button _btnEkle;
        private Button _btnGuncelle;
        private Button _btnSifreSifirla;
        private Button _btnSil;
        private Button _btnTemizle;

        private Button _btnYenile;
        private DataGridView _grid;
        private Label _lblKayitSayisi;

        public KullanicilarForm(Kullanici aktifKullanici)
        {
            _kullaniciService = new KullaniciService();
            _aktifKullanici = aktifKullanici;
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
            Text = "Kullanıcı Yönetimi";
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
                Text = "Yeni Çalışan / Patron",
                Font = ThemeHelper.FontAltBaslik,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(20, 16),
                Size = new Size(295, 24)
            };

            Panel kirmiziCizgi = new Panel
            {
                BackColor = ThemeHelper.Kirmizi,
                Location = new Point(20, 44),
                Size = new Size(60, 3)
            };

            _lblModBilgi = new Label
            {
                Text = "Yeni kullanıcı hesabı oluşturuluyor.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 52),
                Size = new Size(295, 18)
            };

            Label lblAd = EtiketOlustur("Ad Soyad *", 20, 76);
            _txtAdSoyad = new TextBox
            {
                Location = new Point(20, 96),
                Size = new Size(295, 26),
                MaxLength = 100,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblKul = EtiketOlustur("Kullanıcı Adı * (boşluksuz)", 20, 130);
            _txtKullaniciAdi = new TextBox
            {
                Location = new Point(20, 150),
                Size = new Size(295, 26),
                MaxLength = 50,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblRol = EtiketOlustur("Yetki Rolü *", 20, 184);
            _cmbRol = new ComboBox
            {
                Location = new Point(20, 204),
                Size = new Size(295, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = ThemeHelper.FontNormal
            };
            _cmbRol.Items.AddRange(new object[] { "Çalışan", "Patron" });
            _cmbRol.SelectedIndex = 0;

            Label lblSifre = EtiketOlustur("Şifre * (en az 6)", 20, 238);
            _txtSifre = new TextBox
            {
                Location = new Point(20, 258),
                Size = new Size(142, 26),
                MaxLength = 64,
                UseSystemPasswordChar = true,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSifreTekrar = EtiketOlustur("Şifre Tekrar *", 173, 238);
            _txtSifreTekrar = new TextBox
            {
                Location = new Point(173, 258),
                Size = new Size(142, 26),
                MaxLength = 64,
                UseSystemPasswordChar = true,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSoru = EtiketOlustur("Güvenlik Sorusu *", 20, 292);
            _cmbSoru = new ComboBox
            {
                Location = new Point(20, 312),
                Size = new Size(295, 26),
                DropDownStyle = ComboBoxStyle.DropDown,
                MaxLength = 200,
                Font = ThemeHelper.FontNormal
            };
            _cmbSoru.Items.AddRange(SifreHelper.HazirGuvenlikSorulari);
            _cmbSoru.SelectedIndex = 0;

            _lblCevapEtiket = EtiketOlustur("Güvenlik Cevabı *", 20, 346);
            _txtCevap = new TextBox
            {
                Location = new Point(20, 366),
                Size = new Size(295, 26),
                MaxLength = 100,
                Font = ThemeHelper.FontNormal,
                BorderStyle = BorderStyle.FixedSingle
            };

            _chkAktif = new CheckBox
            {
                Text = "Hesap Aktif (Giriş yapabilir)",
                Checked = true,
                Font = ThemeHelper.FontKalin,
                ForeColor = ThemeHelper.MetinKoyu,
                Location = new Point(20, 400),
                AutoSize = true
            };

            _btnEkle = new Button
            {
                Text = "Ekle",
                Location = new Point(20, 430),
                Size = new Size(142, 36)
            };
            ThemeHelper.StilKirmiziButon(_btnEkle);
            _btnEkle.Click += BtnEkle_Click;

            _btnGuncelle = new Button
            {
                Text = "Bilgileri Güncelle",
                Location = new Point(173, 430),
                Size = new Size(142, 36)
            };
            ThemeHelper.StilSiyahButon(_btnGuncelle);
            _btnGuncelle.Click += BtnGuncelle_Click;

            _btnSifreSifirla = new Button
            {
                Text = "Şifre Sıfırla",
                Location = new Point(20, 474),
                Size = new Size(142, 36)
            };
            ThemeHelper.StilBeyazButon(_btnSifreSifirla);
            _btnSifreSifirla.Click += BtnSifreSifirla_Click;

            _btnSil = new Button
            {
                Text = "Sil",
                Location = new Point(173, 474),
                Size = new Size(142, 36)
            };
            ThemeHelper.StilBeyazButon(_btnSil);
            _btnSil.ForeColor = ThemeHelper.Kirmizi;
            _btnSil.Click += BtnSil_Click;

            _btnTemizle = new Button
            {
                Text = "Yeni Kayıt İçin Temizle",
                Location = new Point(20, 518),
                Size = new Size(295, 34)
            };
            ThemeHelper.StilBeyazButon(_btnTemizle);
            _btnTemizle.Click += delegate { FormuTemizle(); };

            Label lblIpucu = new Label
            {
                Text = "Not: Düzenlerken şifre değiştirmek için 'Şifre Sıfırla' butonunu kullanın. Çalışan şifresini ve güvenlik cevabını unutursa buradan sıfırlayabilirsiniz.",
                Font = ThemeHelper.FontKucuk,
                ForeColor = ThemeHelper.MetinSoluk,
                Location = new Point(20, 560),
                Size = new Size(295, 48)
            };

            solPanel.Controls.AddRange(new Control[]
            {
                _lblFormBaslik, kirmiziCizgi, _lblModBilgi,
                lblAd, _txtAdSoyad,
                lblKul, _txtKullaniciAdi,
                lblRol, _cmbRol,
                lblSifre, _txtSifre,
                lblSifreTekrar, _txtSifreTekrar,
                lblSoru, _cmbSoru,
                _lblCevapEtiket, _txtCevap,
                _chkAktif,
                _btnEkle, _btnGuncelle, _btnSifreSifirla, _btnSil, _btnTemizle,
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
                Text = "Patron ve Çalışan Hesapları",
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
                Text = "Toplam 0 kullanıcı",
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
                FillWeight = 32
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AdSoyad",
                HeaderText = "Ad Soyad",
                FillWeight = 120
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "KullaniciAdi",
                HeaderText = "Kullanıcı Adı",
                FillWeight = 100
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RolGosterim",
                HeaderText = "Rol",
                FillWeight = 70
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DurumGosterim",
                HeaderText = "Durum",
                FillWeight = 65
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "GuvenlikSorusu",
                HeaderText = "Güvenlik Sorusu",
                FillWeight = 155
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

        private void Listele()
        {
            try
            {
                List<Kullanici> liste = _kullaniciService.TumunuGetir();
                _grid.DataSource = null;
                _grid.DataSource = liste;
                _grid.ClearSelection();
                _lblKayitSayisi.Text = "Toplam " + liste.Count + " kullanıcı";
            }
            catch (Exception ex)
            {
                _grid.DataSource = new List<Kullanici>();
                _lblKayitSayisi.Text = "Bağlantı kurulamadı";
                UiHelper.HataGoster("Kullanıcılar yüklenirken hata oluştu:\n" + ex.Message);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            string rolKodu = _cmbRol.SelectedItem != null && _cmbRol.SelectedItem.ToString() == "Patron"
                ? "Patron"
                : "Calisan";

            string hata;
            int id = _kullaniciService.Ekle(
                _txtAdSoyad.Text,
                _txtKullaniciAdi.Text,
                _txtSifre.Text,
                _txtSifreTekrar.Text,
                rolKodu,
                _cmbSoru.Text,
                _txtCevap.Text,
                _chkAktif.Checked,
                out hata);

            if (id > 0)
            {
                UiHelper.BilgiGoster("Yeni kullanıcı hesabı başarıyla oluşturuldu.");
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
                UiHelper.UyariGoster("Lütfen tablodan güncellenecek kullanıcıyı seçin.");
                return;
            }

            string rolKodu = _cmbRol.SelectedItem != null && _cmbRol.SelectedItem.ToString() == "Patron"
                ? "Patron"
                : "Calisan";

            string hata;
            if (_kullaniciService.BilgiGuncelle(
                _aktifKullanici.Id,
                _seciliId,
                _txtAdSoyad.Text,
                _txtKullaniciAdi.Text,
                rolKodu,
                _cmbSoru.Text,
                _txtCevap.Text,
                _chkAktif.Checked,
                out hata))
            {
                UiHelper.BilgiGoster("Kullanıcı bilgileri güncellendi.");
                FormuTemizle();
                Listele();
            }
            else
            {
                UiHelper.UyariGoster(hata);
            }
        }

        private void BtnSifreSifirla_Click(object sender, EventArgs e)
        {
            if (_seciliId <= 0)
            {
                UiHelper.UyariGoster("Lütfen tablodan şifresi sıfırlanacak kullanıcıyı seçin.");
                return;
            }

            using (Form dialog = new Form())
            {
                dialog.Text = "Şifre Sıfırla - " + _txtKullaniciAdi.Text;
                dialog.ClientSize = new Size(360, 224);
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.BackColor = ThemeHelper.Beyaz;
                dialog.Font = ThemeHelper.FontNormal;
                dialog.AutoScaleMode = AutoScaleMode.None;

                Label lbl1 = EtiketOlustur("Yeni Şifre (en az 6 karakter)", 22, 20);
                TextBox txt1 = new TextBox
                {
                    Location = new Point(22, 42),
                    Size = new Size(316, 28),
                    MaxLength = 64,
                    UseSystemPasswordChar = true,
                    BorderStyle = BorderStyle.FixedSingle
                };

                Label lbl2 = EtiketOlustur("Yeni Şifre (Tekrar)", 22, 80);
                TextBox txt2 = new TextBox
                {
                    Location = new Point(22, 102),
                    Size = new Size(316, 28),
                    MaxLength = 64,
                    UseSystemPasswordChar = true,
                    BorderStyle = BorderStyle.FixedSingle
                };

                CheckBox chkGoster = new CheckBox
                {
                    Text = "Şifreleri göster",
                    Font = ThemeHelper.FontKucuk,
                    ForeColor = ThemeHelper.MetinSoluk,
                    Location = new Point(22, 136),
                    AutoSize = true
                };
                chkGoster.CheckedChanged += delegate
                {
                    txt1.UseSystemPasswordChar = !chkGoster.Checked;
                    txt2.UseSystemPasswordChar = !chkGoster.Checked;
                };

                Button btnKaydet = new Button
                {
                    Text = "Şifreyi Kaydet",
                    Location = new Point(22, 168),
                    Size = new Size(190, 36)
                };
                ThemeHelper.StilKirmiziButon(btnKaydet);
                btnKaydet.Click += delegate
                {
                    string hata;
                    if (_kullaniciService.PatronSifreSifirla(_seciliId, txt1.Text, txt2.Text, out hata))
                    {
                        UiHelper.BilgiGoster("Kullanıcının şifresi başarıyla sıfırlandı.");
                        dialog.DialogResult = DialogResult.OK;
                        dialog.Close();
                    }
                    else
                    {
                        UiHelper.UyariGoster(hata);
                    }
                };

                Button btnIptal = new Button
                {
                    Text = "İptal",
                    Location = new Point(222, 168),
                    Size = new Size(116, 36)
                };
                ThemeHelper.StilBeyazButon(btnIptal);
                btnIptal.Click += delegate { dialog.Close(); };

                dialog.Controls.AddRange(new Control[] { lbl1, txt1, lbl2, txt2, chkGoster, btnKaydet, btnIptal });
                dialog.ShowDialog(this);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId <= 0)
            {
                UiHelper.UyariGoster("Lütfen tablodan silinecek kullanıcıyı seçin.");
                return;
            }

            if (!UiHelper.OnayAl("'" + _txtAdSoyad.Text + "' kullanıcısını kalıcı olarak silmek istediğinize emin misiniz?\n(Silmek yerine pasif yaparak da girişini kapatabilirsiniz.)"))
            {
                return;
            }

            string hata;
            if (_kullaniciService.Sil(_aktifKullanici.Id, _seciliId, out hata))
            {
                UiHelper.BilgiGoster("Kullanıcı silindi.");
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

            Kullanici secili = _grid.Rows[e.RowIndex].DataBoundItem as Kullanici;
            if (secili == null)
            {
                return;
            }

            _seciliId = secili.Id;
            _txtAdSoyad.Text = secili.AdSoyad;
            _txtKullaniciAdi.Text = secili.KullaniciAdi;
            _cmbRol.SelectedItem = secili.PatronMu ? "Patron" : "Çalışan";
            _cmbSoru.Text = secili.GuvenlikSorusu;
            _txtCevap.Text = string.Empty;
            _lblCevapEtiket.Text = "Yeni Güvenlik Cevabı (değişmeyecekse boş)";
            _chkAktif.Checked = secili.Aktif;

            _txtSifre.Text = string.Empty;
            _txtSifreTekrar.Text = string.Empty;
            _txtSifre.Enabled = false;
            _txtSifreTekrar.Enabled = false;

            _lblFormBaslik.Text = "Kullanıcı Düzenle (#" + secili.Id + ")";
            _lblModBilgi.Text = "Seçili hesap: " + secili.KullaniciAdi;
            _btnEkle.Enabled = false;
            _btnGuncelle.Enabled = true;
            _btnSifreSifirla.Enabled = true;
            _btnSil.Enabled = true;
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            string prop = _grid.Columns[e.ColumnIndex].DataPropertyName;
            if (prop == "DurumGosterim")
            {
                bool aktif = e.Value.ToString() == "Aktif";
                e.CellStyle.BackColor = aktif ? Color.FromArgb(220, 252, 231) : ThemeHelper.KirmiziAcik;
                e.CellStyle.ForeColor = aktif ? Color.FromArgb(22, 101, 52) : ThemeHelper.KirmiziKoyu;
                e.CellStyle.Font = ThemeHelper.FontKalin;
            }
            else if (prop == "RolGosterim" && e.Value.ToString() == "Patron")
            {
                e.CellStyle.ForeColor = ThemeHelper.Kirmizi;
                e.CellStyle.Font = ThemeHelper.FontKalin;
            }
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            _txtAdSoyad.Text = string.Empty;
            _txtKullaniciAdi.Text = string.Empty;
            _cmbRol.SelectedIndex = 0;
            _txtSifre.Text = string.Empty;
            _txtSifreTekrar.Text = string.Empty;
            _txtSifre.Enabled = true;
            _txtSifreTekrar.Enabled = true;
            _cmbSoru.SelectedIndex = 0;
            _txtCevap.Text = string.Empty;
            _lblCevapEtiket.Text = "Güvenlik Cevabı *";
            _chkAktif.Checked = true;

            _lblFormBaslik.Text = "Yeni Çalışan / Patron";
            _lblModBilgi.Text = "Yeni kullanıcı hesabı oluşturuluyor.";
            _btnEkle.Enabled = true;
            _btnGuncelle.Enabled = false;
            _btnSifreSifirla.Enabled = false;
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