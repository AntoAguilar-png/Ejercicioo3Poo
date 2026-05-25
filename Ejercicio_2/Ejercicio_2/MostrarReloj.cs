using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    public class MostrarReloj
    {

        public static void MostrarRelojes()
        {
            var reloj1 = new RelojDigital();

            reloj1.hora = 20;
            reloj1.minutos = 10;
            reloj1.segundos = 30;

            Console.WriteLine("---- Reloj 1 ----");
            reloj1.MostrarHora();


            Console.WriteLine();

            var reloj2 = new RelojDigital();

            reloj2.hora = 15;
            reloj2.minutos = 30;
            reloj2.segundos = 25;

            Console.WriteLine("---- Reloj 2 ----");
            reloj2.MostrarHora();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();


        }
    }
}