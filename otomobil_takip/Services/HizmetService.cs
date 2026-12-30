using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;
using otomobil_takip.Repositories;
using otomobil_takip.Validators;

namespace otomobil_takip.Services
{
    public class HizmetService
    {
        private readonly HizmetRepository _hizmetRepository;

        public HizmetService()
        {
            _hizmetRepository = new HizmetRepository();
        }

        public List<Hizmet> TumunuGetir()
        {
            return _hizmetRepository.TumunuGetir();
        }

        public int Ekle(Hizmet hizmet, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (!HizmetValidator.Dogrula(hizmet, out hataMesaji))
            {
                return 0;
            }

            hizmet.HizmetAdi = hizmet.HizmetAdi.Trim();

            try
            {
                return _hizmetRepository.Ekle(hizmet);
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return 0;
            }
            catch (Exception ex)
            {
                hataMesaji = "Hizmet eklenirken beklenmeyen bir hata oluştu: " + ex.Message;
                return 0;
            }
        }

        public bool Guncelle(Hizmet hizmet, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (hizmet == null || hizmet.Id <= 0)
            {
                hataMesaji = "Güncellenecek hizmet seçilmedi.";
                return false;
            }

            if (!HizmetValidator.Dogrula(hizmet, out hataMesaji))
            {
                return false;
            }

            hizmet.HizmetAdi = hizmet.HizmetAdi.Trim();

            try
            {
                bool sonuc = _hizmetRepository.Guncelle(hizmet);
                if (!sonuc)
                {
                    hataMesaji = "Hizmet bulunamadı veya güncellenemedi.";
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
                hataMesaji = "Hizmet güncellenirken beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        public bool Sil(int id, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (id <= 0)
            {
                hataMesaji = "Silinecek hizmet seçilmedi.";
                return false;
            }

            try
            {
                bool sonuc = _hizmetRepository.Sil(id);
                if (!sonuc)
                {
                    hataMesaji = "Silinecek hizmet bulunamadı.";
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
                hataMesaji = "Hizmet silinirken beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        private string MySqlHataMesaji(MySqlException ex)
        {
            if (ex.Number == 0 || ex.Number == 1042)
                return "Veritabanına bağlanılamadı. XAMPP'ta MySQL'in açık olduğundan emin olun.";
            if (ex.Number == 1451)
                return "Bu hizmet mevcut randevularda kullanıldığı için silinemez.";
            return "Veritabanı hatası: " + ex.Message;
        }
    }
}