using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio9
{
    public class Cafetera
    {
        private int capacidadMaxima;
        private int capacidadActual;

        public int capacidadmaxima
        {
            get { return capacidadMaxima; }
            set { capacidadMaxima = value; }
        }

        public int capacidadactual
        {
            get { return capacidadActual; }
            set { capacidadActual = value; }
        }

        public Cafetera()
        {

        }

        public void llenarCafetera()
        {
            capacidadActual = capacidadMaxima;
        }

        public void servirTaza(int cantidad)
        {
            capacidadActual = capacidadActual + cantidad;
        }

        public void vaciarCafetera()
        {
            capacidadActual = 0;
        }

    }
}
