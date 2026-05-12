using SõidukiteProjekt;
using System;
using System.Collections.Generic;
using System.Text;

namespace SõidukiteProjekt
{
    public class Jalgratas : ISõiduk
    {
        private string mudel;      // Jalgrata mudel
        private double vahemaa;    // Läbitud vahemaa kilomeetrites

        // Konstruktor – mark ja vahemaa
        public Jalgratas(string mudel, double vahemaa)
        {
            this.mudel = mudel;
            this.vahemaa = vahemaa;
        }

        // Jalgratas ei kasuta kütust – kulu on alati 0
        public double ArvutaKulu()
        {
            return 0.0;
        }

        // Tagastab läbitud vahemaa
        public double ArvutaVahemaa()
        {
            return vahemaa;
        }

        // Kuvab jalgrata info
        public override string ToString()
        {
            return $"Jalgratas ({mudel}), Vahemaa: {ArvutaVahemaa()} km, Kulu: {ArvutaKulu():F2} € (tasuta!)";
        }
    }
}