using System;
using System.Collections.Generic;
using System.Linq;

namespace LakossagNyilvantartas
{
    public class KeresesTelepulesSzerint
    {
        public List<Szemely> Lakosok { get; set; }

        public KeresesTelepulesSzerint(List<Szemely> lakosok)
        {
            Lakosok = lakosok ?? new List<Szemely>();
        }

        public List<Szemely> Kereses(string telepulesNev)
        {
            if (string.IsNullOrWhiteSpace(telepulesNev))
            {
                Console.WriteLine("Nem adtál meg települést!");
                return new List<Szemely>();
            }

            List<Szemely> talalatok = Lakosok.Where(
                x => x != null && !x.Torolt &&
                     x.Lakhely?.Nev != null &&
                     string.Equals(x.Lakhely.Nev.Trim(), telepulesNev.Trim(),
                                   StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (talalatok.Count > 0)
            {
                Console.WriteLine($"{telepulesNev} lakosai ({talalatok.Count} fő):");
                foreach (var lakos in talalatok)
                {
                    Console.WriteLine($"- {lakos.VezetekNev} {lakos.KeresztNev} (Azonosító: {lakos.Azonosito?.Ertek})");
                }
            }
            else
            {
                Console.WriteLine("Ezen a településen nem található lakos!");
            }

            return talalatok;
        }
    }
}
