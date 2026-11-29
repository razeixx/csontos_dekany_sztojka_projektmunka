using System;
using System.Collections.Generic;
using System.Linq;

namespace LakossagNyilvantartas
{
    public class SzuresEletkorSzerint
    {
        public List<Szemely> Lakosok { get; set; }

        public SzuresEletkorSzerint(List<Szemely> lakosok)
        {
            Lakosok = lakosok;
        }

        // Életkor-tartományra szűr, a két szélső érték is benne van (pl. 18-30).
        public List<Szemely> Szures(int tol, int ig)
        {
            List<Szemely> talalatok = Lakosok.Where(
                x => !x.Torolt &&
                     x.Eletkor() >= tol &&
                     x.Eletkor() <= ig
            ).ToList();

            if (talalatok.Count > 0)
            {
                Console.WriteLine($"{tol}-{ig} éves lakosok ({talalatok.Count} fő):");
                foreach (var lakos in talalatok)
                {
                    Console.WriteLine($"- {lakos.VezetekNev} {lakos.KeresztNev}, {lakos.Eletkor()} éves (Azonosító: {lakos.Azonosito.Ertek})");
                }
            }
            else
            {
                Console.WriteLine("Ebben a korosztályban nem található lakos!");
            }

            return talalatok;
        }
    }
}
