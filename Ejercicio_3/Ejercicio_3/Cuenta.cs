using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    public class Cuenta
    {
        private string Titular;
        private int Saldo;

        public string titular
        {
            get { return Titular; }
            set { Titular = value; }
        }

        public int saldo
        {
            get { return Saldo; }
            //No se pone set pq no se puede modificar directamente.
        }

        public Cuenta ()
        {

        }

        public Cuenta (string titular, int saldo)
        {
            this.Titular = titular;
            this.Saldo = saldo;
        }

        //el saldo se modicia aca
        public void Despositar (int cantidad)
        {
            Saldo = Saldo + cantidad;

        }

        public void Retirar ( int cantidad)
        {
            if (cantidad <= Saldo) 
            {
                Saldo = Saldo - cantidad;
            }else
            {
                Console.WriteLine("No se puede retirar dinerp. ¡Saldo Insuficiente!");
            }

        }

    }
}
