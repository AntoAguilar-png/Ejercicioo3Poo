using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    internal class MostrarCuenta
    {
        public static void MostrarCuentas()
        {
            var Cuenta1 = new Cuenta();

            Cuenta1.titular = "Juan";

            Cuenta1.Despositar(1000);
            Cuenta1.Retirar(500);

            Console.WriteLine("---- Cuenta Bancaria ----");
            Console.WriteLine("Titular: " + Cuenta1.titular);
            Console.WriteLine("Saldo: " + Cuenta1.saldo);

            Console.WriteLine();

            var Cuenta2 = new Cuenta();

            Cuenta2.titular = "Anto";

            Cuenta2.Despositar(5000);
            Cuenta2.Retirar(3000);

            Console.WriteLine("---- Cuenta Bancaria ----");
            Console.WriteLine("Titular: " + Cuenta2.titular);
            Console.WriteLine("Saldo: " + Cuenta2.saldo);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();



        }

    }
}
