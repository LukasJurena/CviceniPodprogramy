using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CviceniPodprogramy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.
            //procedura na vypis cisel od 1 do n, pass by value
            int cislo = 5;
            VypisCisla(cislo);

            //1.
            //procedura na vypis cisel od 1 do n, pass by reference
            int cislo2 = 5;
            VypisCisla(ref cislo2);
            Console.WriteLine(cislo2);

            //2.
            //funkce nasobici dve cisla
            int vysledek = Nasob(4, 5);
            Console.WriteLine(vysledek);

            //3.
            //procedura - zvyseni cisla o 10, pass by value
            int a = 5;
            ZvysHodnotou(a);
            Console.WriteLine(a);

            //3.
            //procedura - zvyseni cisla o 10, pass by reference
            int b = 5;
            ZvysOdkazem(ref b);
            Console.WriteLine(b);
            //4.
            //funkce popisveku, pass by value
            Console.WriteLine(PopisVeku(8));
            Console.WriteLine(PopisVeku(15));
            Console.WriteLine(PopisVeku(25));
        }
        //1.
        static void VypisCisla(int n)
        {
            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine(i);
            }
        }
        //1.
        static void VypisCisla(ref int n)
        {
            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine(i);
            }

            n = 100;
        }
        //2.
        static int Nasob(int a, int b)
        {
            return a * b;
        }
        //3.
        static void ZvysHodnotou(int x)
        {
            x += 10;
        }
        //3.
        static void ZvysOdkazem(ref int x)
        {
            x += 10;
        }
        //4.
        static string PopisVeku(int vek)
        {
            if (vek < 10)
            {
                return "Dítě";
            }
            else if (vek <= 17)
            {
                return "Školák";
            }
            else
            {
                return "Dospělý";
            }
        }
    }
}
