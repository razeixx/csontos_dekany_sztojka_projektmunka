using System;
using System.Collections.Generic;
using System.Linq;

namespace LakossagNyilvantartas
{
    public class SzuresRegioSzerint
    {
        public List<Szemely> Lakosok { get; set; }

        public SzuresRegioSzerint(List<Szemely> lakosok)
        {
            Lakosok = lakosok ?? new List<Szemely>();
        }

        public List<Szemely> Szures(string regioNev)
        {
            if (string.IsNullOrWhiteSpace(regioNev))
            {
                Console.WriteLine("Nem adtál meg régiót!");
                return new List<Szemely>();
            }

            List<Szemely> talalatok = Lakosok.Where(
                x => x != null && !x.Torolt &&
                     x.Lakhely?.Megye?.Regio?.Nev != null &&
                     string.Equals(x.Lakhely.Megye.Regio.Nev.Trim(), regioNev.Trim(),
                                   StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (talalatok.Count > 0)
            {
                Console.WriteLine($"{regioNev} lakosai ({talalatok.Count} fő):");
                foreach (var lakos in talalatok)
                {
                    Console.WriteLine($"- {lakos.VezetekNev} {lakos.KeresztNev} (Azonosító: {lakos.Azonosito?.Ertek})");
                }
            }
            else
            {
                Console.WriteLine("Ebben a régióban nem található lakos!");
            }

            return talalatok;
        }
    }
}
