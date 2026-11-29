using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LakossagNyilvantartas
{
    public static class Adattarolo
    {
        private const string Fajl = "lakosok.txt";

        public static List<Szemely> Betoltes()
        {
            var lakosok = new List<Szemely>();

            if (!File.Exists(Fajl))
                return lakosok;

            foreach (string sor in File.ReadAllLines(Fajl))
            {
                if (sor.Trim() == "" || sor.StartsWith("#"))
                    continue;

                string[] m = sor.Split(';');

                lakosok.Add(new Szemely
                {
                    Azonosito = new Azonosito { Ertek = m[0] },
                    VezetekNev = m[1],
                    KeresztNev = m[2],
                    SzuletesiDatum = DateTime.Parse(m[3]),
                    Nem = m[4],
                    Torolt = bool.Parse(m[5]),
                    Lakhely = m[6] == "" ? null : new Telepules
                    {
                        Nev = m[6],
                        Iranyitoszam = m[7],
                        Tipus = (TelepulesTipus)Enum.Parse(typeof(TelepulesTipus), m[8]),
                        Megye = new Megye { Nev = m[9], Regio = new Regio(m[10]) }
                    }
                });
            }

            return lakosok;
        }

        public static void Mentes(List<Szemely> lakosok)
        {
            File.WriteAllLines(Fajl, lakosok.Select(l => string.Join(";",
                l.Azonosito.Ertek,
                l.VezetekNev,
                l.KeresztNev,
                l.SzuletesiDatum.ToString("yyyy-MM-dd"),
                l.Nem,
                l.Torolt,
                l.Lakhely?.Nev,
                l.Lakhely?.Iranyitoszam,
                l.Lakhely?.Tipus ?? TelepulesTipus.Kozseg,
                l.Lakhely?.Megye?.Nev,
                l.Lakhely?.Regio?.Nev)));
        }
    }
}
