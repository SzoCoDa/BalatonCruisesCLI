using System;
using System.Collections.Generic;
using System.Text;

namespace BalatonCruisesCLI
{
    internal class Cruise
    {
        public DateTime Datum { get; set; }
        public string Jarat { get; set; }
        public string Kikoto { get; set; }
        public double Tav_km { get; set; }
        public int Ido_perc { get; set; }
        public int Utasok { get; set; }
        public string Kapitany { get; set; }
        public override string ToString()
        {
            return "\n\t "+ Jarat + " (" + Kikoto + "), " + Datum.ToString("yyyy.MM.dd.") +", " + Tav_km + " km, " + Ido_perc + " perc, " + Utasok + " utas, kapitány: " + Kapitany ;
        }
    }
}
