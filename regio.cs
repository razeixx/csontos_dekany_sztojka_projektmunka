using System.Collections.Generic;

namespace LakossagNyilvantartas
{
    public class Regio
    {
        public string Nev { get; set; }
        public List<Megye> Megyek { get; set; } = new List<Megye>();

        public Regio(string nev)
        {
            Nev = nev;
            Megyek = new List<Megye>();
        }
    }
}
