using System;

namespace otomobil_takip.Models
{
    public class Arac
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public string Plaka { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Yil { get; set; }
        public int Kilometre { get; set; }

        public string MusteriAdi { get; set; } = string.Empty;
        public string PlakaOzet
        {
            get { return Plaka + " - " + Marka + " " + Model + " (" + MusteriAdi + ")"; }
        }
    }
}