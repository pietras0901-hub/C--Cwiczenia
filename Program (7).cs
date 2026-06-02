using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;  // pierwszy składnik
            int b;  // drugi składnik
            int c;  // suma
            bool wynikParsowaniaA = false;
            bool wynikParsowaniaB = false;

            Console.WriteLine("Wprowadź 2 dowolne liczby całkowite");
            Console.WriteLine("/n");

            Console.WriteLine("Podaj liczbę a i naciśnij ENTER: ");
            string tempA = Console.ReadLine();
            wynikParsowaniaA = int.TryParse(tempA, out a);

            Console.WriteLine("Podaj liczbę b i naciśnij ENTER: ");
            string tempB = Console.ReadLine();
            wynikParsowaniaB = int.TryParse(tempB, out b);

            Console.WriteLine();
            string tempC = Console.ReadLine();
           
            if (wynikParsowaniaA == true && wynikParsowaniaB == true) 
            {
                c = a + b;

            }
            else
            {
            

            }

        }
    }
}
