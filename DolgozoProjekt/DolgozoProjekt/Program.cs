using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (StreamReader sr = new StreamReader("adatok.txt"))
            {
                List<Dolgozok> dolgozok = new List<Dolgozok>();
                while (!sr.EndOfStream)
                {
                    string sor = sr.ReadLine();
                    string[] adatok = sor.Split(' ');
                    Dolgozok dolgozo = new Dolgozok();
                    dolgozo.vezeteknev = adatok[0];
                    dolgozo.keresztnev = adatok[1];
                    dolgozo.nem = adatok[2];
                    dolgozo.eletkor = int.Parse(adatok[3]);
                    dolgozo.fizetes = int.Parse(adatok[4]);
                    dolgozo.ft = adatok[5];
                    dolgozok.Add(dolgozo);
                }
                Console.WriteLine("1. feladat: Dolgozók száma: " + dolgozok.Count);
                Console.Write("2. feladat: 25 év alattiak összfizetése: ");
                double osszfizetes = 0;
                foreach (var item in dolgozok)
                {
                    if (item.eletkor < 25)
                    {
                        osszfizetes += item.fizetes;
                    }
                }
                Console.WriteLine(osszfizetes + " Ft");
                Console.WriteLine("5. feladat: A legnagyobb fizetésű dolgozó adatai:");
                int maxfizetes = 0;
                foreach (var item in dolgozok)
                {
                    if (item.fizetes > maxfizetes)
                    {
                        maxfizetes = item.fizetes;
                    }
                }
                foreach (var item in dolgozok)
                {
                    if (item.fizetes == maxfizetes)
                    {
                        Console.WriteLine("A dolgozó neve: " + item.vezeteknev + item.keresztnev);
                        Console.WriteLine("Neme: " + item.nem);
                        Console.WriteLine("Életkora: " + item.eletkor);
                        Console.WriteLine("Fizetése: " + item.fizetes + " Ft");
                    }
                }
                Console.WriteLine("6. feladat: Kérem adjon meg egy összeget: ");
                string bekeres = Console.ReadLine();
                try
                {
                    int bekeresint = int.Parse(bekeres);
                    foreach (var item in dolgozok)
                    {
                        if (item.fizetes > bekeresint)
                        {
                            Console.Write("Van olyan dolgozó, akinek a fizetése " + bekeresint + " Ft felett van  ");
                            break;
                        }
                        else
                        {
                            Console.Write("Nincs olyan dolgozó, akinek a fizetése " + bekeresint + " Ft felett van  ");
                            break;
                        }
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Nem számot adott meg.");
                }
                using (StreamWriter sw = new StreamWriter("diakok.txt"))
                {
                    foreach (var item in dolgozok)
                    {
                        if (item.eletkor < 18)
                        {
                            sw.WriteLine($"{item.vezeteknev} {item.keresztnev} {item.nem} {item.eletkor} {item.fizetes} {item.ft}");
                        }
                    }
                }
            }
        }
    }
}
