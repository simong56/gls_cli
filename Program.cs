using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GLS_CLI
{
    internal class Program
    {
        static List<AutoAdat> adatok = new List<AutoAdat>();
        static void Main(string[] args)
        {
            //1.
            StreamReader sr = new StreamReader("GLS.txt");
            while (!sr.EndOfStream)
            {
                adatok.Add(new AutoAdat(sr.ReadLine()));
            }
            sr.Close();

            //2.
            int i = 0;
            foreach (var item in adatok)
            {
                i++;
            }
            Console.WriteLine($"2. feladat: Az autó használatban töltött napjainak száma: {i}");

            //3.
            List <string> nevek = new List<string>();
            foreach (var item in adatok)
            {
                if (!nevek.Contains(item.nev))
                {
                    nevek.Add(item.nev);
                }
            }
            Console.Write("3. feladat: Az autókat használók névsora:");
            Console.WriteLine(string.Join(", ", nevek));

            //4.
            int osszKm = 0;
            foreach (var item in adatok)
            {
                osszKm += item.napiKm;
            }
            Console.WriteLine($"4. feladat: Az összes megtett kilométer: {osszKm}km");

            //5.
            int napiAtlagCalc(int napiFogyasztas, List<AutoAdat> lista)
            {
                if (napiFogyasztas <= 0 || lista.Any(x => x.fogyasztas < 0 || x.napiKm <= 0)) return 0;
                int totalKm = lista.Sum(x => x.napiKm);
                if (totalKm == 0) return 0;
                return (int)((double)napiFogyasztas / (totalKm / 100.0));
            }

            //6.



            //double atlagFogyasztas = (double)adatok.Sum(x => x.fogyasztas) / adatok.Sum(x => x.napiKm) * 100;
            //Console.WriteLine($"Havi átlagos fogyasztás: {atlagFogyasztas:F2} liter/100 km");

        }
    }
}
