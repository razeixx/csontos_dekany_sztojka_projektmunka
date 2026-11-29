using System;
using System.Collections.Generic;
using System.Linq;

namespace LakossagNyilvantartas
{
    public class SzuresMegyeSzerint
    {
        public List<Szemely> Lakosok { get; set; }

        public SzuresMegyeSzerint(List<Szemely> lakosok)
        {
            Lakosok = lakosok ?? new List<Szemely>();
        }

        public List<Szemely> Szures(string megyeNev)
        {
            if (string.IsNullOrWhiteSpace(megyeNev))
            {
                Console.WriteLine("Nem adtál meg megyét!");
                return new List<Szemely>();
            }

            List<Szemely> talalatok = Lakosok.Where(
                x => x != null && !x.Torolt &&
                     x.Lakhely?.Megye?.Nev != null &&
                     string.Equals(x.Lakhely.Megye.Nev.Trim(), megyeNev.Trim(),
                                   StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (talalatok.Count > 0)
            {
                Console.WriteLine($"{megyeNev} lakosai ({talalatok.Count} fő):");
                foreach (var lakos in talalatok)
                {
                    Console.WriteLine($"- {lakos.VezetekNev} {lakos.KeresztNev} (Azonosító: {lakos.Azonosito?.Ertek})");
                }
            }
            else
            {
                Console.WriteLine("Ebben a megyében nem található lakos!");
            }

            return talalatok;
        }
    }
}
