using System;
using System.Collections.Generic;

namespace LakossagNyilvantartas
{
    public class MegyeiLakosszamitas
    {
        public List<Szemely> Lakosok { get; set; }
        private readonly Dictionary<string, string> _telepulesToMegye;

        public MegyeiLakosszamitas(List<Szemely> lakosok,
                                   Dictionary<string, string> telepulesToMegye)
        {
            Lakosok = lakosok ?? new List<Szemely>();
            _telepulesToMegye = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (telepulesToMegye != null)
            {
                foreach (var par in telepulesToMegye)
                    _telepulesToMegye[par.Key.Trim()] = par.Value;
            }
        }

        // Egy megye lakossága
        public int Szamol(string megyeNev)
        {
            if (string.IsNullOrWhiteSpace(megyeNev))
                return 0;

            int db = 0;
            foreach (Szemely lakos in Lakosok)
            {
                if (lakos == null || lakos.Torolt || lakos.Lakhely == null)
                    continue;

                string telepules = lakos.Lakhely.Nev?.Trim() ?? "";
                string megye;
                if (_telepulesToMegye.TryGetValue(telepules, out megye)
                    && string.Equals(megye, megyeNev.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    db++;
                }
            }
            return db;
        }

        // Összes megye lakossága
        public Dictionary<string, int> Osszes()
        {
            var eredmeny = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (Szemely lakos in Lakosok)
            {
                if (lakos == null || lakos.Torolt || lakos.Lakhely == null)
                    continue;

                string telepules = lakos.Lakhely.Nev?.Trim() ?? "";
                string megye;
                if (!_telepulesToMegye.TryGetValue(telepules, out megye))
                    megye = "Ismeretlen megye";

                if (eredmeny.ContainsKey(megye)) eredmeny[megye]++;
                else eredmeny[megye] = 1;
            }
            return eredmeny;
        }

        public void Kiir(string megyeNev)
        {
            Console.WriteLine(megyeNev + " megye: " + Szamol(megyeNev) + " fő a tesztadatok alapján");
        }
    }
}
