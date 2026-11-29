using System;
using System.Collections.Generic;
using System.Linq;

namespace LakossagNyilvantartas
{
    public class KeresesNevSzerint
    {
        public List<Szemely> Lakosok { get; set; }

        public KeresesNevSzerint(List<Szemely> lakosok)
        {
            Lakosok = lakosok ?? new List<Szemely>();
        }

        public List<Szemely> Kereses(string keresettNev)
        {
            if (string.IsNullOrWhiteSpace(keresettNev))
            {
                Console.WriteLine("Nem adtál meg nevet!");
                return new List<Szemely>();
            }

            string kereses = keresettNev.Trim();

            List<Szemely> talalatok = Lakosok.Where(
                x => x != null && !x.Torolt &&
                     $"{x.VezetekNev} {x.KeresztNev}".IndexOf(kereses,
                         StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();

            if (talalatok.Count > 0)
            {
                Console.WriteLine($"Találatok száma ({keresettNev}): {talalatok.Count} fő");
                foreach (var lakos in talalatok)
                {
                    Console.WriteLine($"- {lakos.VezetekNev} {lakos.KeresztNev} (Azonosító: {lakos.Azonosito?.Ertek})");
                }
            }
            else
            {
                Console.WriteLine("Nem található ilyen nevű lakos!");
            }

            return talalatok;
        }
    }
}
