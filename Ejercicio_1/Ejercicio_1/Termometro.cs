using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_1
{
    public class Termometro
    {
        private double temperatura;

        public double Temperatura
        {
            get { return temperatura; }
            set
            {
                if (value < -273.15)
                {
                    temperatura = value;
                }
                else
                {
                    Console.WriteLine("Temperatura no valida");
                }
            }
        }

        public Termometro()
        {

        }

        public Termometro(double temperatura)
        {
            this.Temperatura = temperatura;
        }

        public double Medida1() //Metodo Fahrenheit
        {
            return Temperatura + 100;
        }

        public double Medida2() //Metodo Kelvin
        {
            return Temperatura + 200;
        }

    }
}
