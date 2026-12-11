using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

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
        public string cim { get; set; }
        public List<string> szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<string> kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }

        [JsonIgnore]
        public string SzerzokMegjelenitese => string.Join(", ", szerzok);

        [JsonIgnore]
        public string KategoriakMegjelenitese => string.Join(", ", kategoriak);

        public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
    }
}
