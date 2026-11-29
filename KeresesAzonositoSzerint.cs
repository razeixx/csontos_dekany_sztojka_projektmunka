using System;
using System.Collections.Generic;
using System.Linq;

namespace LakossagNyilvantartas
{
    public class KeresesAzonositoSzerint
    {
        public List<Szemely> Lakosok { get; set; }

        public KeresesAzonositoSzerint(List<Szemely> lakosok)
        {
            Lakosok = lakosok ?? new List<Szemely>();
        }

        public Szemely Kereses(string azonosito)
        {
            if (string.IsNullOrWhiteSpace(azonosito))
            {
                Console.WriteLine("Nem adtál meg azonosítót!");
                return null;
            }

            Szemely talalat = Lakosok.FirstOrDefault(
                x => x != null && !x.Torolt && x.Azonosito != null &&
                     string.Equals(x.Azonosito.Ertek?.ToString(), azonosito.Trim(),
                                   StringComparison.OrdinalIgnoreCase)
            );

            if (talalat != null)
            {
                Console.WriteLine($"Lakos megtalálva: {talalat.VezetekNev} {talalat.KeresztNev} ({talalat.SzuletesiHely}, {talalat.SzuletesiDatum:yyyy.MM.dd.})");
            }
            else
            {
                Console.WriteLine("Nem található lakos ezzel az azonosítóval!");
            }

            return talalat;
        }
    }
}
