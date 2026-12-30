using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;
using otomobil_takip.Repositories;
using otomobil_takip.Validators;

namespace otomobil_takip.Services
{
    public class AracService
    {
        private readonly AracRepository _aracRepository;

        public AracService()
        {
            _aracRepository = new AracRepository();
        }

        public List<Arac> TumunuGetir()
        {
            return _aracRepository.TumunuGetir();
        }

        public List<Arac> MusteriyeGoreGetir(int musteriId)
        {
            if (musteriId <= 0)
            {
                return new List<Arac>();
            }
            return _aracRepository.MusteriyeGoreGetir(musteriId);
        }

        public List<Arac> Ara(string aramaMetni)
        {
            if (string.IsNullOrWhiteSpace(aramaMetni))
            {
                return _aracRepository.TumunuGetir();
            }
            return _aracRepository.Ara(aramaMetni);
        }

        public Arac IdIleGetir(int id)
        {
            if (id <= 0)
            {
                return null;
            }
            return _aracRepository.IdIleGetir(id);
        }

        public int Ekle(Arac arac, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (arac != null)
            {
                arac.Plaka = PlakaDuzenle(arac.Plaka);
            }

            if (!AracValidator.Dogrula(arac, out hataMesaji))
            {
                return 0;
            }

            arac.Marka = arac.Marka.Trim();
            arac.Model = arac.Model.Trim();

            try
            {
                if (_aracRepository.PlakaVarMi(arac.Plaka))
                {
                    hataMesaji = "Bu plaka zaten sistemde kayıtlı.";
                    return 0;
                }

                return _aracRepository.Ekle(arac);
            }
            catch (MySqlException ex)
            {
                hataMesaji = MySqlHataMesaji(ex);
                return 0;
            }
            catch (Exception ex)
            {
                hataMesaji = "Araç eklenirken beklenmeyen bir hata oluştu: " + ex.Message;
                return 0;
            }
        }

        public bool Guncelle(Arac arac, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (arac == null || arac.Id <= 0)
            {
                hataMesaji = "Güncellenecek araç seçilmedi.";
                return false;
            }

            arac.Plaka = PlakaDuzenle(arac.Plaka);

            if (!AracValidator.Dogrula(arac, out hataMesaji))
            {
                return false;
            }

            arac.Marka = arac.Marka.Trim();
            arac.Model = arac.Model.Trim();

            try
            {
                if (_aracRepository.PlakaVarMi(arac.Plaka, arac.Id))
                {
                    hataMesaji = "Bu plaka başka bir araçta kayıtlı.";
                    return false;
                }

                bool sonuc = _aracRepository.Guncelle(arac);
                if (!sonuc)
                {
                    hataMesaji = "Araç bulunamadı veya güncellenemedi.";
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
                hataMesaji = "Araç güncellenirken beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        public bool Sil(int id, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (id <= 0)
            {
                hataMesaji = "Silinecek araç seçilmedi.";
                return false;
            }

            try
            {
                bool sonuc = _aracRepository.Sil(id);
                if (!sonuc)
                {
                    hataMesaji = "Silinecek araç bulunamadı.";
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
                hataMesaji = "Araç silinirken beklenmeyen bir hata oluştu: " + ex.Message;
                return false;
            }
        }

        private string PlakaDuzenle(string plaka)
        {
            string temiz = (plaka ?? string.Empty).Trim().ToUpper(CultureInfo.InvariantCulture);
            return Regex.Replace(temiz, @"\s+", " ");
        }

        private string MySqlHataMesaji(MySqlException ex)
        {
            if (ex.Number == 0 || ex.Number == 1042)
                return "Veritabanına bağlanılamadı. XAMPP'ta MySQL'in açık olduğundan emin olun.";
            if (ex.Number == 1062)
                return "Bu plaka zaten kayıtlı.";
            if (ex.Number == 1452)
                return "Seçilen müşteri veritabanında bulunamadı.";
            return "Veritabanı hatası: " + ex.Message;
        }
    }
}