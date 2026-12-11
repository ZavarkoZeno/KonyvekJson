using System;
using System.Collections.Generic;
using System.Text;

namespace Konyvek
{
    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public override string ToString()
        {
            return $"Kiado: {nev}, Kiadás éve: {kiadas_ev}, Ország: {orszag}";
        }

        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }
    }

    internal class Konyv
    {
        public string cím { get; set; }
        public string szerzo { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public string kategoria { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }

        public Konyv(string cím, string szerzo, Kiado kiado, int oldalszam, string kategoria, int ar, bool elkeszult)
        {
            this.cím = cím;
            this.szerzo = szerzo;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoria = kategoria;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
    }
}
