using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_07
{
    internal class Dino
    {
        public string Nev {  get; set; }
        public int Eletkor { get; set; }
        public bool Ragadozo { get; set; }

        public Dino()
        {
            Nev = "Ismeretlen";
            Eletkor = 0;
            Ragadozo = false;
        }

        public Dino(string mev)
        {
            Nev = mev;
            Eletkor = 0;
            Ragadozo = true;
        }

        public Dino(string nev, int eletkor, bool ragadozo)
        {
            Nev = nev;
            Eletkor = eletkor;
            Ragadozo = ragadozo;
        }
    }
}
