using System;

namespace otomobil_takip.Models
{
    public class Hizmet
    {
        public int Id { get; set; }
        public string HizmetAdi { get; set; } = string.Empty;
        public int TahminiSureDk { get; set; }
        public decimal TahminiUcret { get; set; }

        public string HizmetOzet
        {
            get { return HizmetAdi + " (" + TahminiUcret.ToString("N0") + " TL)"; }
        }
    }
}