using System;
using System.Collections.Generic;
using System.Text;

namespace Priklad1.Třídy
{
    public class Elektromobil : Vozidlo
    {
        public Elektromobil(int hodiny) : base("Elektromobil", hodiny, 20)
        {

        }

        public override decimal VypocetTrzby()
        {
            return Cena * (Hodiny - 1);
        }
    }
}
