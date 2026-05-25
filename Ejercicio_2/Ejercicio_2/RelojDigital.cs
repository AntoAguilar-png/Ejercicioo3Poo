using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    public class RelojDigital
    {
        private int Hora;
        private int Minuto;
        private int Segundos;

        public int hora
        {
            get { return Hora; }
            set
            {
                if (value >= 0 && value < 24)
                {
                    Hora = value;
                }
                else
                {
                    Console.WriteLine("Hora no valida");
                }
            }

        }

        public int minutos
        {
            get { return Minuto; }
            set
            {
                if (value >= 0 && value < 60)
                {
                    Minuto = value;
                }
                else
                {
                    Console.WriteLine("Minuto no valido");
                }
            }

        }

        public int segundos
        {
            get { return Segundos; }
            set
            {
                if (value >= 0 && value < 60)
                {
                    Segundos = value;
                }
                else
                {
                    Console.WriteLine("Segundos no valido");
                }
            }
        }

        public RelojDigital()
        {

        }

        public RelojDigital(int hora, int minuto, int segundos)
        {
            this. Hora = hora;
            this.Minuto = minuto;
            this.Segundos = segundos;
        }

        public void MostrarHora()
        {
            Console.WriteLine(hora + "hs " + minutos + "min " + segundos + "seg");
        }
    }
}
