using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;
using otomobil_takip.Repositories;
using otomobil_takip.Utils;
using otomobil_takip.Validators;

namespace otomobil_takip.Services
{
    public class KullaniciService
    {
        private readonly KullaniciRepository _repository;

        public KullaniciService()
        {
            _repository = new KullaniciRepository();
        }

        public bool IlkKurulumDurumu(out bool gerekli, out string hataMesaji)
        {
            gerekli = false;
            hataMesaji = string.Empty;

            try
            {
                gerekli = _repository.KullaniciSayisi() == 0;
                return true;
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return false;
            }
            catch (Exception ex)
            {
                hataMesaji = "Veritabanı kontrol edilirken hata oluştu: " + ex.Message;
                return false;
            }
        }

        public List<Kullanici> TumunuGetir()
        {
            return _repository.TumunuGetir();
        }

        public Kullanici GirisYap(string kullaniciAdi, string sifre, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            string temizKullaniciAdi = (kullaniciAdi ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(temizKullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                hataMesaji = "Lütfen kullanıcı adı ve şifrenizi girin.";
                return null;
            }

            try
            {
                Kullanici kullanici = _repository.KullaniciAdiIleGetir(temizKullaniciAdi);
                if (kullanici == null)
                {
                    hataMesaji = "Kullanıcı adı veya şifre hatalı.";
                    return null;
                }

                if (!kullanici.Aktif)
                {
                    hataMesaji = "Bu hesap pasif durumdadır. Patron ile iletişime geçin.";
                    return null;
                }

                if (!SifreHelper.MetinDogrula(sifre, kullanici.SifreHash))
                {
                    hataMesaji = "Kullanıcı adı veya şifre hatalı.";
                    return null;
                }

                kullanici.SifreHash = string.Empty;
                kullanici.GuvenlikCevapHash = string.Empty;
                return kullanici;
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return null;
            }
            catch (Exception ex)
            {
                hataMesaji = "Giriş sırasında beklenmeyen bir hata oluştu: " + ex.Message;
                return null;
            }
        }

        public string GuvenlikSorusuGetir(string kullaniciAdi, out string hataMesaji)
        {
            hataMesaji = string.Empty;
            string temiz = (kullaniciAdi ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(temiz))
            {
                hataMesaji = "Lütfen kullanıcı adınızı yazın.";
                return null;
            }

            try
            {
                Kullanici kullanici = _repository.KullaniciAdiIleGetir(temiz);
                if (kullanici == null)
                {
                    hataMesaji = "Bu kullanıcı adına ait bir hesap bulunamadı.";
                    return null;
                }

                if (!kullanici.Aktif)
                {
                    hataMesaji = "Bu hesap pasif olduğu için şifre sıfırlanamaz. Patron ile iletişime geçin.";
                    return null;
                }

                return kullanici.GuvenlikSorusu;
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return null;
            }
            catch (Exception ex)
            {
                hataMesaji = "Bilgiler getirilirken hata oluştu: " + ex.Message;
                return null;
            }
        }

        public bool SifremiUnuttumSifirla(string kullaniciAdi, string guvenlikCevabi, string yeniSifre, string yeniSifreTekrar, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            string temizKullaniciAdi = (kullaniciAdi ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(temizKullaniciAdi))
            {
                hataMesaji = "Lütfen önce kullanıcı adınızı girin.";
                return false;
            }

            if (!KullaniciValidator.GuvenlikCevabiGecerliMi(guvenlikCevabi, out hataMesaji))
            {
                return false;
            }

            if (!KullaniciValidator.SifreGecerliMi(yeniSifre, yeniSifreTekrar, out hataMesaji))
            {
                return false;
            }

            try
            {
                Kullanici kullanici = _repository.KullaniciAdiIleGetir(temizKullaniciAdi);
                if (kullanici == null || !kullanici.Aktif)
                {
                    hataMesaji = "Aktif kullanıcı bulunamadı.";
                    return false;
                }

                if (!SifreHelper.GuvenlikCevabiDogrula(guvenlikCevabi, kullanici.GuvenlikCevapHash))
                {
                    hataMesaji = "Güvenlik sorusunun cevabı hatalı.";
                    return false;
                }

                string yeniHash = SifreHelper.MetniHashle(yeniSifre);
                bool sonuc = _repository.SifreGuncelle(kullanici.Id, yeniHash);
                if (!sonuc)
                {
                    hataMesaji = "Şifre güncellenemedi.";
                }
                return sonuc;
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return false;
            }
            catch (Exception ex)
            {
                hataMesaji = "Şifre sıfırlanırken hata oluştu: " + ex.Message;
                return false;
            }
        }

        public int IlkPatronOlustur(string adSoyad, string kullaniciAdi, string sifre, string sifreTekrar, string guvenlikSorusu, string guvenlikCevabi, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            try
            {
                if (_repository.KullaniciSayisi() > 0)
                {
                    hataMesaji = "İlk kurulum zaten tamamlanmış. Normal giriş yapın.";
                    return 0;
                }
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return 0;
            }

            return Ekle(adSoyad, kullaniciAdi, sifre, sifreTekrar, "Patron", guvenlikSorusu, guvenlikCevabi, true, out hataMesaji);
        }

        public int Ekle(string adSoyad, string kullaniciAdi, string sifre, string sifreTekrar, string rol, string guvenlikSorusu, string guvenlikCevabi, bool aktif, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (!KullaniciValidator.KullaniciBilgiDogrula(adSoyad, kullaniciAdi, rol, guvenlikSorusu, out hataMesaji))
            {
                return 0;
            }

            if (!KullaniciValidator.SifreGecerliMi(sifre, sifreTekrar, out hataMesaji))
            {
                return 0;
            }

            if (!KullaniciValidator.GuvenlikCevabiGecerliMi(guvenlikCevabi, out hataMesaji))
            {
                return 0;
            }

            try
            {
                if (_repository.KullaniciAdiVarMi(kullaniciAdi))
                {
                    hataMesaji = "Bu kullanıcı adı zaten kullanılıyor.";
                    return 0;
                }

                Kullanici yeni = new Kullanici
                {
                    AdSoyad = adSoyad.Trim(),
                    KullaniciAdi = kullaniciAdi.Trim(),
                    SifreHash = SifreHelper.MetniHashle(sifre),
                    Rol = rol,
                    GuvenlikSorusu = guvenlikSorusu.Trim(),
                    GuvenlikCevapHash = SifreHelper.GuvenlikCevabiHashle(guvenlikCevabi),
                    Aktif = aktif
                };

                return _repository.Ekle(yeni);
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return 0;
            }
            catch (Exception ex)
            {
                hataMesaji = "Kullanıcı eklenirken hata oluştu: " + ex.Message;
                return 0;
            }
        }

        public bool BilgiGuncelle(int islemYapanId, int hedefId, string adSoyad, string kullaniciAdi, string rol, string guvenlikSorusu, string yeniGuvenlikCevabi, bool aktif, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (hedefId <= 0)
            {
                hataMesaji = "Güncellenecek kullanıcı seçilmedi.";
                return false;
            }

            if (!KullaniciValidator.KullaniciBilgiDogrula(adSoyad, kullaniciAdi, rol, guvenlikSorusu, out hataMesaji))
            {
                return false;
            }

            string yeniCevapHash = null;
            if (!string.IsNullOrWhiteSpace(yeniGuvenlikCevabi))
            {
                if (!KullaniciValidator.GuvenlikCevabiGecerliMi(yeniGuvenlikCevabi, out hataMesaji))
                {
                    return false;
                }
                yeniCevapHash = SifreHelper.GuvenlikCevabiHashle(yeniGuvenlikCevabi);
            }

            try
            {
                Kullanici mevcut = _repository.IdIleGetir(hedefId);
                if (mevcut == null)
                {
                    hataMesaji = "Kullanıcı bulunamadı.";
                    return false;
                }

                if (islemYapanId == hedefId && (!aktif || rol != "Patron"))
                {
                    hataMesaji = "Kendi hesabınızı pasife alamaz veya Patron yetkinizi kaldıramazsınız.";
                    return false;
                }

                if (mevcut.Rol == "Patron" && mevcut.Aktif && (!aktif || rol != "Patron"))
                {
                    if (_repository.AktifPatronSayisi() <= 1)
                    {
                        hataMesaji = "Sistemde en az bir aktif Patron hesabı bulunmalıdır.";
                        return false;
                    }
                }

                if (_repository.KullaniciAdiVarMi(kullaniciAdi, hedefId))
                {
                    hataMesaji = "Bu kullanıcı adı zaten başka bir hesapta kullanılıyor.";
                    return false;
                }

                bool sonuc = _repository.BilgiGuncelle(hedefId, adSoyad, kullaniciAdi, rol, guvenlikSorusu, yeniCevapHash, aktif);
                if (!sonuc)
                {
                    hataMesaji = "Kullanıcı güncellenemedi.";
                }
                return sonuc;
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return false;
            }
            catch (Exception ex)
            {
                hataMesaji = "Kullanıcı güncellenirken hata oluştu: " + ex.Message;
                return false;
            }
        }

        public bool PatronSifreSifirla(int hedefId, string yeniSifre, string yeniSifreTekrar, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (hedefId <= 0)
            {
                hataMesaji = "Şifresi sıfırlanacak kullanıcı seçilmedi.";
                return false;
            }

            if (!KullaniciValidator.SifreGecerliMi(yeniSifre, yeniSifreTekrar, out hataMesaji))
            {
                return false;
            }

            try
            {
                string yeniHash = SifreHelper.MetniHashle(yeniSifre);
                bool sonuc = _repository.SifreGuncelle(hedefId, yeniHash);
                if (!sonuc)
                {
                    hataMesaji = "Kullanıcı bulunamadı veya şifre güncellenemedi.";
                }
                return sonuc;
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return false;
            }
            catch (Exception ex)
            {
                hataMesaji = "Şifre güncellenirken hata oluştu: " + ex.Message;
                return false;
            }
        }

        public bool Sil(int islemYapanId, int hedefId, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (hedefId <= 0)
            {
                hataMesaji = "Silinecek kullanıcı seçilmedi.";
                return false;
            }

            if (islemYapanId == hedefId)
            {
                hataMesaji = "Şu an giriş yaptığınız kendi hesabınızı silemezsiniz.";
                return false;
            }

            try
            {
                Kullanici mevcut = _repository.IdIleGetir(hedefId);
                if (mevcut == null)
                {
                    hataMesaji = "Kullanıcı bulunamadı.";
                    return false;
                }

                if (mevcut.Rol == "Patron" && mevcut.Aktif && _repository.AktifPatronSayisi() <= 1)
                {
                    hataMesaji = "Sistemdeki son aktif Patron hesabı silinemez.";
                    return false;
                }

                bool sonuc = _repository.Sil(hedefId);
                if (!sonuc)
                {
                    hataMesaji = "Kullanıcı silinemedi.";
                }
                return sonuc;
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return false;
            }
            catch (Exception ex)
            {
                hataMesaji = "Kullanıcı silinirken hata oluştu: " + ex.Message;
                return false;
            }
        }

        private string MySqlHataMesaji(MySqlException ex)
        {
            if (ex.Number == 0 || ex.Number == 1042)
                return "Veritabanına bağlanılamadı. XAMPP'ta MySQL'in yeşil (çalışır) olduğundan emin olun.";
            if (ex.Number == 1146)
                return "'kullanicilar' tablosu bulunamadı. Lütfen phpMyAdmin'deki SQL kodunu çalıştırın.";
            if (ex.Number == 1062)
                return "Bu kullanıcı adı zaten kayıtlı.";
            return "Veritabanı hatası: " + ex.Message;
        }
    }
}