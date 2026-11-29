using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace LakossagNyilvantartas
{
    public static class Adattarolo
    {
        private const string Fajl = "lakosok.txt";

        // Akkor lesz hamis, ha a mentés adatvesztést okozhatna
        private static bool menthet = true;

        // ---------- Fájlbetöltés ----------
        public static List<Szemely> Betoltes()
        {
            var lakosok = new List<Szemely>();

            if (!File.Exists(Fajl))
            {
                Uzenet("Nincs adatfájl, a program üres listával indul.");
                return lakosok;
            }

            string[] sorok;

            try
            {
                sorok = File.ReadAllLines(Fajl);
            }
            catch (Exception ex)
            {
                menthet = false;
                Uzenet("Nem sikerült megnyitni a fájlt: " + ex.Message + " A mentés kikapcsolva.");
                return lakosok;
            }

            int hibak = 0;

            // Már látott azonosítók (egyediség ellenőrzéséhez)
            var azonositok = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < sorok.Length; i++)
            {
                if (sorok[i].Trim() == "" || sorok[i].StartsWith("#"))
                    continue;

                Szemely lakos = SorFeldolgozasa(sorok[i]);

                if (lakos == null)
                {
                    Console.WriteLine("Hibás adat a(z) " + (i + 1) + ". sorban, kihagyva.");
                    hibak++;
                }
                else if (!azonositok.Add(lakos.Azonosito.Ertek.ToString()))
                {
                    Console.WriteLine("Duplikált azonosító a(z) " + (i + 1) + ". sorban, kihagyva.");
                    hibak++;
                }
                else
                {
                    lakosok.Add(lakos);
                }
            }

            // ---------- Hibás adatállomány ----------
            if (hibak > 0)
            {
                // Mentés előtt másolatot készítünk, hogy a hibás sorok ne vesszenek el
                string masolat = "lakosok_hibas_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";

                try
                {
                    File.Copy(Fajl, masolat);
                    Uzenet(hibak + " hibás sor. Az eredeti fájl másolata: " + masolat);
                }
                catch (Exception ex)
                {
                    menthet = false;
                    Uzenet("Nem sikerült a másolat: " + ex.Message + " A mentés kikapcsolva.");
                }
            }
            // ---------- Üres adatállomány ----------
            else if (lakosok.Count == 0)
            {
                Uzenet("Az adatfájl üres, nincs betölthető lakos.");
            }
            else
            {
                Console.WriteLine("Betöltve: " + lakosok.Count + " lakos.");
            }

            return lakosok;
        }

        // ---------- Fájlmentés ----------
        public static void Mentes(List<Szemely> lakosok)
        {
            if (!menthet)
            {
                Console.WriteLine("A mentés ki van kapcsolva, mert a betöltés hibás volt.");
                return;
            }

            if (lakosok == null)
            {
                Console.WriteLine("A mentés nem sikerült: nincs mentendő lista.");
                return;
            }

            string ideiglenes = Fajl + ".tmp";

            try
            {
                // Először felépítjük az összes sort, így hiba esetén az eredeti fájl nem sérül
                List<string> sorok = lakosok
                    .Where(l => l != null)
                    .Select(l => string.Join(";",
                        l.Azonosito?.Ertek,
                        l.VezetekNev,
                        l.KeresztNev,
                        l.SzuletesiDatum.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        l.Nem,
                        l.Torolt,
                        l.Lakhely?.Nev,
                        l.Lakhely?.Iranyitoszam,
                        l.Lakhely?.Tipus,
                        l.Lakhely?.Megye?.Nev,
                        l.Lakhely?.Regio?.Nev))
                    .ToList();

                // Ideiglenes fájlba írunk, és csak sikeres írás után cseréljük az eredetit
                File.WriteAllLines(ideiglenes, sorok);
                File.Copy(ideiglenes, Fajl, true);
                File.Delete(ideiglenes);

                Console.WriteLine("Mentve: " + sorok.Count + " lakos.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("A mentés nem sikerült: " + ex.Message);
            }
        }

        // Hibás sor esetén null értéket ad vissza
        private static Szemely SorFeldolgozasa(string sor)
        {
            string[] m = sor.Split(';').Select(x => x.Trim()).ToArray();

            DateTime datum;
            bool torolt;
            TelepulesTipus tipus = TelepulesTipus.Kozseg;

            if (m.Length != 11 ||
                m[0] == "" || m[1] == "" || m[2] == "" ||
                !DateTime.TryParseExact(m[3], "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out datum) ||
                datum.Date > DateTime.Today ||
                !bool.TryParse(m[5], out torolt) ||
                (m[6] != "" && !Enum.TryParse(m[8], out tipus)))
            {
                return null;
            }

            return new Szemely
            {
                Azonosito = new Azonosito { Ertek = m[0] },
                VezetekNev = m[1],
                KeresztNev = m[2],
                SzuletesiDatum = datum,
                Nem = m[4],
                Torolt = torolt,
                Lakhely = m[6] == "" ? null : new Telepules
                {
                    Nev = m[6],
                    Iranyitoszam = m[7],
                    Tipus = tipus,
                    Megye = m[9] == "" ? null : new Megye
                    {
                        Nev = m[9],
                        Regio = m[10] == "" ? null : new Regio(m[10])
                    }
                }
            };
        }

        // Megállunk, mert a menü törölné a képernyőt
        private static void Uzenet(string szoveg)
        {
            Console.WriteLine(szoveg);
            Console.WriteLine("Nyomj ENTER-t a folytatáshoz!");
            Console.ReadLine();
        }
    }
}
