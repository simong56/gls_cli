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
                int atlag = 0;

                foreach (var item in lista)
                {
                    atlag += item.fogyasztas;
                }
                atlag = atlag / lista.Count;
                return atlag;
            }
            Console.WriteLine($"5. feladat: A napi átlagos fogyasztás: {napiAtlagCalc(0, adatok)} liter");
        }
    }
}
