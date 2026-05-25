using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio6
{
    internal class MostrarPaso
    {
        public static void MostrarCalculadora()
        {
            var Usuario1 = new CalculadoraPasos();

            Usuario1.nombreusuario = "Juan";
            Usuario1.metadiaria = 1000;

            Usuario1.RegistrarPasos(1500);

            Console.WriteLine("---- USUARIO 1 ----");
            Console.WriteLine("Nombre: " + Usuario1.nombreusuario);
            Console.WriteLine("Meta Diaria: " + Usuario1.metadiaria);
            Console.WriteLine("Total de Pasos Realizados: " + Usuario1.MostrarPasos());

            Console.WriteLine();

            Console.WriteLine("Objetivo cumplido: " + Usuario1.ObjetivoCumplido());

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
