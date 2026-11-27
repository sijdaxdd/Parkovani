using System;
using System.Collections.Generic;
using System.Text;

namespace Priklad1.Třídy
{
    public class Vozidlo
    {
        public string Nazev { get; set; }
        public int Hodiny { get; set; }
        public decimal Cena { get; set;}

        public Vozidlo(string nazev, int hodiny, decimal cena)
        {
            Nazev = nazev;
            Hodiny = hodiny;
            Cena = cena;
        }

        public virtual decimal VypocetTrzby()
        {
            return Hodiny * Cena;
        }

        public override string ToString()
        {
            return $"{Nazev} - {Hodiny} hodiny - {VypocetTrzby()} Kč";
        }

    }
}
