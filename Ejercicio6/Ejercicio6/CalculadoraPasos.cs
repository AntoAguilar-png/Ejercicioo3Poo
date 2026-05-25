using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio6
{
    public class CalculadoraPasos
    {
        private string NombreUsuario;
        private int MetaDiaria;
        private int TotalPasos;
        public string nombreusuario
        {
            get { return NombreUsuario; }
            set {NombreUsuario = value; }
        }

        public int metadiaria
        {
            get { return MetaDiaria; }
            set { MetaDiaria = value; }

        }


        public void RegistrarPasos (int Pasos) 
        {
            TotalPasos= TotalPasos + Pasos;
        
        }


        public bool ObjetivoCumplido() // bool es que solo puede tener dos valores (verdadero/true o falso/false).
        {
            return TotalPasos >= MetaDiaria;
        }

        public int MostrarPasos()
        {
            return TotalPasos;
        }
    }

}
