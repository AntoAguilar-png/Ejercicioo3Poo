using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace Ejercicio_7
{
    public class Rectangulo
    {
        private double Ancho;
        private double Alto;
        

        public double ancho
        {
            get { return Ancho; }
            set { if (value > 0)
                {
                    Ancho = value;
                }
                else
                {
                    Console.WriteLine("Valor Invalido");
                }
            }
        }

        public double alto
        {
            get { return Alto; }
            set
            {
                if (value > 0)
                {
                    Alto = value;
                }
                else
                {
                    Console.WriteLine("Valor Invalido");
                }
            }
        }

        public Rectangulo()
        {

        }

        public Rectangulo(double ancho, double alto)
        {
            this.Ancho = ancho;
            this.Alto = alto;
        }

        public double Area()
        {
            return Ancho * Alto;
        }

        public double Perimetro()
        {
            return (2 * Ancho) + (2 * Alto);
        }

    }
}
