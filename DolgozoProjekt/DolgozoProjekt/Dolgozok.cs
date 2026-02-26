using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Dolgozok
    {
        public string vezeteknev;
        public string keresztnev;
        public string nem;
        public int eletkor;
        public int fizetes;
        public string ft;
        override public string ToString()
        {
            return $"{vezeteknev} {keresztnev} {nem} {eletkor} {fizetes} {ft}";
        }
    }
}
