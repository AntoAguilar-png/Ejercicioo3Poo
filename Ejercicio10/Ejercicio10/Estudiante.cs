using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio10
{
    public class Estudiante
    {
        private string Nombre;
        private int Nota1;
        private int Nota2;
        private int Nota3;

        public string nombre
        {
            get { return Nombre; }
            set { Nombre = value; }
        }

        public int nota1
        {
            get { return Nota1; }
            set { Nota1 = value; }
        }

        public int nota2
        {
            get { return Nota2; }
            set { Nota2 = value; }
        }

        public int nota3
        {
            get { return Nota3; }
            set { Nota3 = value; }
        }

        public Estudiante()
        {

        }

        public double calcularPromedio()
        {
            return (nota1 + nota2 + nota3) / 3;
        }

        public void estadoFinal()
        {
            if (calcularPromedio() >= 6)
            {
                Console.WriteLine("Aprobado");
            }
            else
            {
                Console.WriteLine("Desaprobado");
            }

        }


    }
}
