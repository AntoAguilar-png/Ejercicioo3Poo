using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio9
{
    internal class MostrarCafetera
    {
        public static void MostrarCafeteras()
        {
            var Cafetera1 = new Cafetera();

            Cafetera1.capacidadmaxima = 1000;
            Cafetera1.capacidadactual = 500;

            Console.WriteLine("---- CAFETERA 1 ----");
            Console.WriteLine("Capacidad Actual de la Cafetera: " + Cafetera1.capacidadactual);

            Console.WriteLine("Capacidad Maxima de la Cafetera:  " + Cafetera1.capacidadmaxima);

            Cafetera1.llenarCafetera();
            Console.WriteLine("Cafetera llena: " + Cafetera1.capacidadactual);

            Cafetera1.servirTaza(200);
            Console.WriteLine("Despues de servir una taza: " + Cafetera1.capacidadactual);

            Cafetera1.vaciarCafetera();
            Console.WriteLine("Cafetera vacia: " + Cafetera1.capacidadactual);

            Console.WriteLine();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();


        }
    }
}
