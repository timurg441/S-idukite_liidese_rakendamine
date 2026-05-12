using SõidukiteProjekt;
using System;
using System.Collections.Generic;
using System.Text;

namespace SõidukiteProjekt
{
    public class Auto : ISõiduk
    {
        private string mark; // Auto mark (nt Toyota)
        private double kytusekulu; // Kütusekulu liitrit 100 km kohta
        private double vahemaa; // Läbitud vahemaa kilomeetrites
        private double kytusehind; // Kütuse hind liitri eest eurodes

        // Konstruktor võtab vajalikud parameetrid
        public Auto(string mark, double kytusekulu, double vahemaa, double kytusehind)
        {
            this.mark = mark;
            this.kytusekulu = kytusekulu;
            this.vahemaa = vahemaa;
            this.kytusehind = kytusehind;
        }

        // Arvutab kütusekulu: (vahemaa / 100) * kütusekulu * hind
        public double ArvutaKulu()
        {
            return (vahemaa / 100.0) * kytusekulu * kytusehind;
        }

        // Tagastab läbitud vahemaa
        public double ArvutaVahemaa()
        {
            return vahemaa;
        }

        // Kuvab auto info ilusasti
        public override string ToString()
        {
            return $"Auto ({mark}), Vahemaa: {ArvutaVahemaa()} km, Kulu: {ArvutaKulu():F2} €";
        }
    }
}