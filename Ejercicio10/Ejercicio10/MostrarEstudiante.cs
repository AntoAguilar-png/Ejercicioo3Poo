using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio10
{
    internal class MostrarEstudiante
    {
        public static void MostrarEstudiantes()
        {
            var Estudiante1 = new Estudiante();

            Estudiante1.nombre = "Juan";
            Estudiante1.nota1 = 7;
            Estudiante1.nota2 = 8;
            Estudiante1.nota3 = 6;

            Console.WriteLine("Nombre del Estudiante: " + Estudiante1.nombre);

            Console.WriteLine("Promedio: " + Estudiante1.calcularPromedio());

            Estudiante1.estadoFinal();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
