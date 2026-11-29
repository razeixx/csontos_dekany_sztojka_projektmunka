using System;
using System.Collections.Generic;

namespace LakossagNyilvantartas
{
    public class TelepulesiLakosszamitas
    {
        public List<Szemely> Lakosok { get; set; }

        public TelepulesiLakosszamitas(List<Szemely> lakosok)
        {
            Lakosok = lakosok ?? new List<Szemely>();
        }

        // Egy település lakossága
        public int Szamol(string telepulesNev)
        {
            if (string.IsNullOrWhiteSpace(telepulesNev))
                return 0;

            int db = 0;
            foreach (Szemely lakos in Lakosok)
            {
                if (lakos == null || lakos.Torolt || lakos.Lakhely == null)
                    continue;

                if (string.Equals(lakos.Lakhely.Nev?.Trim(), telepulesNev.Trim(),
                                  StringComparison.OrdinalIgnoreCase))
                {
                    db++;
                }
            }
            return db;
        }

        // Az összes település lakossága (csoportosítás)
        public Dictionary<string, int> Osszes()
        {
            var eredmeny = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (Szemely lakos in Lakosok)
            {
                if (lakos == null || lakos.Torolt || lakos.Lakhely == null
                    || string.IsNullOrWhiteSpace(lakos.Lakhely.Nev))
                    continue;

                string nev = lakos.Lakhely.Nev.Trim();
                if (eredmeny.ContainsKey(nev)) eredmeny[nev]++;
                else eredmeny[nev] = 1;
            }
            return eredmeny;
        }

        public void Kiir(string telepulesNev)
        {
            Console.WriteLine(telepulesNev + " lakossága: " + Szamol(telepulesNev) + " fő");
        }
    }
}
