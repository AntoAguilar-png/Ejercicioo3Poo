using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio4
{
    internal class MostrarLibro
    {
        public static void MostrarLibros()
        {
            var Libro1 = new Libro();

            Libro1.titulo = "Culpa Mia";
            Libro1.autor = "Mercedes Ron";
            Libro1.numeroPaginas = 200;

            Console.WriteLine("---- LIBRO 1 ----");
            Console.WriteLine("Titulo: " + Libro1.titulo);
            Console.WriteLine("Autor: " + Libro1.autor);
            Console.WriteLine("Numero de Paginas: " + Libro1.numeroPaginas);

            Console.WriteLine();
            
            Console.WriteLine("El libro es largo?");
            Libro1.EsLargo();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
