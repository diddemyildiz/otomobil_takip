using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;
using otomobil_takip.Repositories;
using otomobil_takip.Validators;

namespace otomobil_takip.Services
{
    public class RandevuService
    {
        private readonly RandevuRepository _randevuRepository;

        public RandevuService()
        {
            _randevuRepository = new RandevuRepository();
        }

        public List<Randevu> TumunuGetir()
        {
            return _randevuRepository.TumunuGetir();
        }

        public List<Randevu> Filtrele(string aramaMetni, string durum, DateTime? baslangic, DateTime? bitis)
        {
            return _randevuRepository.Filtrele(aramaMetni, durum, baslangic, bitis);
        }

        public List<Randevu> TariheGoreGetir(DateTime tarih)
        {
            return _randevuRepository.TariheGoreGetir(tarih);
        }

        public Randevu IdIleGetir(int id)
        {
            if (id <= 0)
            {
                return null;
            }
            return _randevuRepository.IdIleGetir(id);
        }

        public int Ekle(Randevu randevu, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (randevu != null)
            {
                randevu.Durum = string.IsNullOrWhiteSpace(randevu.Durum) ? "Bekliyor" : randevu.Durum.Trim();
                randevu.SikayetAciklama = (randevu.SikayetAciklama ?? string.Empty).Trim();
            }

            if (!RandevuValidator.Dogrula(randevu, out hataMesaji))
            {
                return 0;
            }

            try
            {
                if (randevu.Durum != "Iptal" && _randevuRepository.CakismaVarMi(randevu.RandevuTarihi))
                {
                    hataMesaji = "Seçilen saatin 30 dakika öncesinde veya sonrasında başka bir aktif randevu bulunuyor.";
                    return 0;
                }

                return _randevuRepository.Ekle(randevu);
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return 0;
            }
            catch (Exception ex)
            {
                hataMesaji = "Randevu eklenirken beklenmeyen bir hata oluştu: " + ex.Message;
                return 0;
            }
        }

        public bool Guncelle(Randevu randevu, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (randevu == null || randevu.Id <= 0)
            {
                hataMesaji = "Güncellenecek randevu seçilmedi.";
                return false;
            }

            randevu.Durum = string.IsNullOrWhiteSpace(randevu.Durum) ? "Bekliyor" : randevu.Durum.Trim();
            randevu.SikayetAciklama = (randevu.SikayetAciklama ?? string.Empty).Trim();

            if (!RandevuValidator.Dogrula(randevu, out hataMesaji))
            {
                return false;
            }

            try
            {
                if (randevu.Durum != "Iptal" && _randevuRepository.CakismaVarMi(randevu.RandevuTarihi, randevu.Id))
                {
                    hataMesaji = "Seçilen saatin 30 dakika öncesinde veya sonrasında başka bir aktif randevu bulunuyor.";
                    return false;
                }

                bool sonuc = _randevuRepository.Guncelle(randevu);
                if (!sonuc)
                {
                    hataMesaji = "Randevu bulunamadı veya güncellenemedi.";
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
                hataMesaji = "Randevu güncellenirken beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        public bool DurumGuncelle(int id, string yeniDurum, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (id <= 0)
            {
                hataMesaji = "Durumu değiştirilecek randevu seçilmedi.";
                return false;
            }

            if (!RandevuValidator.DurumGecerliMi(yeniDurum))
            {
                hataMesaji = "Geçersiz randevu durumu seçildi.";
                return false;
            }

            try
            {
                Randevu mevcut = _randevuRepository.IdIleGetir(id);
                if (mevcut == null)
                {
                    hataMesaji = "Randevu bulunamadı.";
                    return false;
                }

                string temizDurum = yeniDurum.Trim();
                if (mevcut.Durum == "Iptal" && temizDurum != "Iptal" && _randevuRepository.CakismaVarMi(mevcut.RandevuTarihi, id))
                {
                    hataMesaji = "Aynı saat aralığında başka bir aktif randevu olduğu için bu randevu yeniden aktifleştirilemiyor.";
                    return false;
                }

                return _randevuRepository.DurumGuncelle(id, temizDurum);
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return false;
            }
            catch (Exception ex)
            {
                hataMesaji = "Randevu durumu güncellenirken beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        public bool Sil(int id, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (id <= 0)
            {
                hataMesaji = "Silinecek randevu seçilmedi.";
                return false;
            }

            try
            {
                bool sonuc = _randevuRepository.Sil(id);
                if (!sonuc)
                {
                    hataMesaji = "Silinecek randevu bulunamadı.";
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
                hataMesaji = "Randevu silinirken beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        private string MySqlHataMesaji(MySqlException ex)
        {
            if (ex.Number == 0 || ex.Number == 1042)
                return "Veritabanına bağlanılamadı. XAMPP'ta MySQL'in açık olduğundan emin olun.";
            if (ex.Number == 1452)
                return "Seçilen araç veya hizmet veritabanında bulunamadı.";
            return "Veritabanı hatası: " + ex.Message;
        }
    }
}