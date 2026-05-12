using SõidukiteProjekt;
using System;
using System.Collections.Generic;
using System.Text;

namespace SõidukiteProjekt
{
    public class ElektriToukeratas : ISõiduk
    {
        private string mudel;           // Tõukeratta mudel
        private double tarbimine;       // Tarbimine kWh / 100 km kohta
        private double vahemaa;         // Läbitud vahemaa kilomeetrites
        private double elektrihind;     // Elektri hind kWh eest eurodes

        // Konstruktor
        public ElektriToukeratas(string mudel, double tarbimine, double vahemaa, double elektrihind)
        {
            this.mudel = mudel;
            this.tarbimine = tarbimine;
            this.vahemaa = vahemaa;
            this.elektrihind = elektrihind;
        }

        // Arvutab elektrikulu: (vahemaa / 100) * tarbimine * elektrihind
        public double ArvutaKulu()
        {
            return (vahemaa / 100.0) * tarbimine * elektrihind;
        }

        // Tagastab läbitud vahemaa
        public double ArvutaVahemaa()
        {
            return vahemaa;
        }

        // Kuvab tõukeratta info
        public override string ToString()
        {
            return $"Elektritõukeratas ({mudel}), Vahemaa: {ArvutaVahemaa()} km, Kulu: {ArvutaKulu():F2} €";
        }
    }
}