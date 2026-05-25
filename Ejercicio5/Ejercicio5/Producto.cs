using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio5
{
    public class Producto
    {
        private int Codigo;
        private string Nombre;
        private double Precio;

        public int codigo
        {
            get { return Codigo; }
            set { Codigo = value; }
        }

        public string nombre
        {
            get { return Nombre; }
            set { Nombre = value; }
        }

        public double precio
        {
            get { return Precio; }
            set { Precio = value; }
        }

        public Producto ()
        {

        }

        public void AplicarDescuento (double porcenjate)
        {
            precio = precio - (precio * porcenjate / 100);
        }


    }
}
