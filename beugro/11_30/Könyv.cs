using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_30
{
    internal class Könyv
    {
        public string Szerzo { get; set; }
        public string Cim { get; set; }
        public int Oldalszam { get; set; }

        public Könyv()
        {
            Szerzo = "";
            Cim = "";
            Oldalszam = 0;
        }

        public Könyv (string cim)
        {
            Szerzo = "";
            Cim = cim;
            Oldalszam = 0;
        }

        public Könyv (string szerzo, string cim, int oldalszam)
        {
            Szerzo = szerzo;
            Cim = cim;
            Oldalszam = oldalszam;
        }
    }
}
