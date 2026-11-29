using System;
using System.Collections.Generic;
using System.Linq;

namespace LakossagNyilvantartas
{
    public class SzuresNemSzerint
    {
        public List<Szemely> Lakosok { get; set; }

        public SzuresNemSzerint(List<Szemely> lakosok)
        {
            Lakosok = lakosok ?? new List<Szemely>();
        }

        public List<Szemely> Szures(string nem)
        {
            if (string.IsNullOrWhiteSpace(nem))
            {
                Console.WriteLine("Nem adtál meg nemet!");
                return new List<Szemely>();
            }

            List<Szemely> talalatok = Lakosok.Where(
                x => x != null && !x.Torolt &&
                     string.Equals(x.Nem.ToString().Trim(), nem.Trim(),
                                   StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (talalatok.Count > 0)
            {
                Console.WriteLine($"{nem} lakosok ({talalatok.Count} fő):");
                foreach (var lakos in talalatok)
                {
                    Console.WriteLine($"- {lakos.VezetekNev} {lakos.KeresztNev} (Azonosító: {lakos.Azonosito?.Ertek})");
                }
            }
            else
            {
                Console.WriteLine("Ilyen nemű lakos nem található!");
            }

            return talalatok;
        }
    }
}
