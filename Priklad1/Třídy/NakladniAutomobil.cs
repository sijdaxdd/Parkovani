using System;
using System.Collections.Generic;
using System.Text;

namespace Priklad1.Třídy
{
    public class NakladniAutomobil : Vozidlo
    {
        public NakladniAutomobil(int hodiny) : base("Nákladní auto", hodiny, 60)
        {

        }
    }
}