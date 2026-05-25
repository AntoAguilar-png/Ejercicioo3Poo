using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio5
{
    internal class MostrarProducto
    {
        public static void MostrarProductos()
        {
            var Producto1 = new Producto();

            Producto1.codigo = 12345;
            Producto1.nombre = "Lavandina";
            Producto1.precio = 1500;

            Console.WriteLine("---- PRODUCTO 1 ----");
            Console.WriteLine("Codigo: " + Producto1.codigo);
            Console.WriteLine("Nombre:  " + Producto1.nombre);
            Console.WriteLine("Precio: " + Producto1.precio);

            Console.WriteLine();

            Producto1.AplicarDescuento(20);
            Console.WriteLine("Precio con descuento: " + Producto1.precio);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();

        }
    }
}
