using SõidukiteProjekt;
using System;
using System.Collections.Generic;
using System.Text;

namespace SõidukiteProjekt
{
    public class Buss : ISõiduk
    {
        private string liin;           // Bussiliin (nt "nr 4")
        private double kytusekulu;     // Kütusekulu liitrit 100 km kohta
        private double vahemaa;        // Läbitud vahemaa kilomeetrites
        private double kytusehind;     // Kütuse hind liitri eest
        private int reisijaid;         // Reisijate arv bussis

        // Konstruktor kõik vajalikud parameetrid
        public Buss(string liin, double kytusekulu, double vahemaa, double kytusehind, int reisijaid)
        {
            this.liin = liin;
            this.kytusekulu = kytusekulu;
            this.vahemaa = vahemaa;
            this.kytusehind = kytusehind;
            this.reisijaid = reisijaid;
        }

        // Kogu kütusekulu jagatakse reisijate arvuga
        public double ArvutaKulu()
        {
            double koguKulu = (vahemaa / 100.0) * kytusekulu * kytusehind;
            // Vältimaks jagamist nulliga
            if (reisijaid <= 0) return koguKulu;
            return koguKulu / reisijaid;
        }

        // Tagastab läbitud vahemaa
        public double ArvutaVahemaa()
        {
            return vahemaa;
        }

        // Kuvab bussi info (kulu ühe reisija kohta)
        public override string ToString()
        {
            return $"Buss (liin {liin}, {reisijaid} reisijat), Vahemaa: {ArvutaVahemaa()} km, Kulu/reisija: {ArvutaKulu():F2} €";
        }
    }
}