using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csokoladek
{
    public class Csokolade
    {
        string Nev;
        string Kategorioa;
        string Iz;
        int Tomeg;
        double Ar;
        bool Alkoholos;
        bool Vegan;

        public Csokolade(string nev, string kategorioa, string iz, int tomeg, double ar, bool alkoholos, bool vegan)
        {
            Nev = nev;
            Kategorioa = kategorioa;
            Iz = iz;
            Tomeg = tomeg;
            Ar = ar;
            Alkoholos = alkoholos;
            Vegan = vegan;
        }

        public override string ToString()
        {
            return $"{Nev} - {Ar}";
        }
    }
}
