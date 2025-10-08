using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GLS_CLI
{
    internal class AutoAdat
    {
        public string datum { get; set; }
        public string nev { get; set; }
        public int napiKm { get; set; }
        public int csomagSzam { get; set; }
        public int fogyasztas { get; set; }

        public AutoAdat(string datum, string nev, int napiKm, int csomagSzam, int fogyasztas)
        {
            this.datum = datum;
            this.nev = nev;
            this.napiKm = napiKm;
            this.csomagSzam = csomagSzam;
            this.fogyasztas = fogyasztas;
        }
        public AutoAdat(string sor)
        {
            string[]adatok = sor.Split(';');
            this.datum = adatok[0];
            this.nev = adatok[1];
            this.napiKm = int.Parse(adatok[2]);
            this.csomagSzam = int.Parse(adatok[3]);
            this.fogyasztas = int.Parse(adatok[4]);
        }
        public override string ToString()
        {
            return base.ToString();
        }

    }
}
