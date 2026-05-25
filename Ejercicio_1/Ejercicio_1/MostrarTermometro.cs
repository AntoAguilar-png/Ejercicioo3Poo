using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_1
{
    internal class MostrarTermometro
    {
        public static void MostrarTermometros()
        {
            var Termometro1 = new Termometro();

            Termometro1.Temperatura = 40;

            Console.WriteLine("---- Termometro 1 ----");
            Console.WriteLine("Temperatura: " + Termometro1.Temperatura);
            Console.WriteLine("Medida 1 (Fahrenheit): " + Termometro1.Medida1());
            Console.WriteLine("Medida 2 (Kelvin): " + Termometro1.Medida2());

            Console.WriteLine();

            var Termometro2 = new Termometro();

            Termometro2.Temperatura = 25;

            Console.WriteLine("---- Termometro 2 ----");
            Console.WriteLine("Temperatura: " + Termometro2.Temperatura);
            Console.WriteLine("Medida 1 (Fahrenheit): " + Termometro2.Medida1());
            Console.WriteLine("Medida 2 (Kelvin): " + Termometro2.Medida2());

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();

        }
    }
}
