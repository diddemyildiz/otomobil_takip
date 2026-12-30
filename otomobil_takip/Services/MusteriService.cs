using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;
using otomobil_takip.Repositories;
using otomobil_takip.Validators;

namespace otomobil_takip.Services
{
    public class MusteriService
    {
        private readonly MusteriRepository _musteriRepository;

        public MusteriService()
        {
            _musteriRepository = new MusteriRepository();
        }

        public List<Musteri> TumunuGetir()
        {
            return _musteriRepository.TumunuGetir();
        }

        public List<Musteri> Ara(string aramaMetni)
        {
            if (string.IsNullOrWhiteSpace(aramaMetni))
            {
                return _musteriRepository.TumunuGetir();
            }
            return _musteriRepository.Ara(aramaMetni);
        }

        public Musteri IdIleGetir(int id)
        {
            if (id <= 0)
            {
                return null;
            }
            return _musteriRepository.IdIleGetir(id);
        }

        public int Ekle(Musteri musteri, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (!MusteriValidator.Dogrula(musteri, out hataMesaji))
            {
                return 0;
            }

            musteri.AdSoyad = musteri.AdSoyad.Trim();
            musteri.Telefon = musteri.Telefon.Trim();
            musteri.Notlar = (musteri.Notlar ?? string.Empty).Trim();

            try
            {
                if (_musteriRepository.TelefonVarMi(musteri.Telefon))
                {
                    hataMesaji = "Bu telefon numarası zaten başka bir müşteride kayıtlı.";
                    return 0;
                }

                return _musteriRepository.Ekle(musteri);
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return 0;
            }
            catch (Exception ex)
            {
                hataMesaji = "Müşteri eklenirken beklenmeyen bir hata oluştu: " + ex.Message;
                return 0;
            }
        }

        public bool Guncelle(Musteri musteri, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (musteri == null || musteri.Id <= 0)
            {
                hataMesaji = "Güncellenecek müşteri seçilmedi.";
                return false;
            }

            if (!MusteriValidator.Dogrula(musteri, out hataMesaji))
            {
                return false;
            }

            musteri.AdSoyad = musteri.AdSoyad.Trim();
            musteri.Telefon = musteri.Telefon.Trim();
            musteri.Notlar = (musteri.Notlar ?? string.Empty).Trim();

            try
            {
                if (_musteriRepository.TelefonVarMi(musteri.Telefon, musteri.Id))
                {
                    hataMesaji = "Bu telefon numarası zaten başka bir müşteride kayıtlı.";
                    return false;
                }

                bool sonuc = _musteriRepository.Guncelle(musteri);
                if (!sonuc)
                {
                    hataMesaji = "Müşteri bulunamadı veya güncellenemedi.";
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
                hataMesaji = "Müşteri güncellenirken beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        public bool Sil(int id, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (id <= 0)
            {
                hataMesaji = "Silinecek müşteri seçilmedi.";
                return false;
            }

            try
            {
                bool sonuc = _musteriRepository.Sil(id);
                if (!sonuc)
                {
                    hataMesaji = "Silinecek müşteri bulunamadı.";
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
                hataMesaji = "Müşteri silinirken beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        private string MySqlHataMesaji(MySqlException ex)
        {
            if (ex.Number == 0 || ex.Number == 1042)
                return "Veritabanına bağlanılamadı. XAMPP'ta MySQL'in açık olduğundan emin olun.";
            if (ex.Number == 1062)
                return "Bu telefon numarası zaten kayıtlı.";
            return "Veritabanı hatası: " + ex.Message;
        }
    }
}