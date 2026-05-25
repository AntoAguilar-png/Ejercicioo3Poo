using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7
{
    internal class MostrarRectangulo
    {
        public static void MostrarRectangulos()
        {
            var Rectangulo1 = new Rectangulo();

            Rectangulo1.ancho = 10;
            Rectangulo1.alto = 5;

            Console.WriteLine("---- RECTANGULO 1 ----");
            Console.WriteLine("Alto: " + Rectangulo1.ancho);
            Console.WriteLine("Ancho: " + Rectangulo1.alto);
            Console.WriteLine("Area: " + Rectangulo1.Area());
            Console.WriteLine("Perimetro: " + Rectangulo1.Perimetro());

            Console.WriteLine();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
