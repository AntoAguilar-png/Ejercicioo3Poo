using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio4
{
    public class Libro
    {
        private string Titulo;
        private string Autor;
        private string Isbn;
        private int NumeroPaginas;

        public string titulo
        {
            get { return Titulo; }
            set { Titulo = value; }
        }

        public string autor
        {
            get { return Autor; }
            set { Autor = value; }
        }

        public string isbn
        {
            get { return Isbn; }
            set { Isbn = value;  }
        }

        public int numeroPaginas
        {
            get { return NumeroPaginas; }
            set { NumeroPaginas = value; }

        }

        public Libro()
        {

        }

        public Libro (string titulo, string autor, string isbn, int numeroPaginas)
        {
            this.Titulo = titulo;   
            this.Autor = autor;
            this.Isbn = isbn;
            this.numeroPaginas= numeroPaginas;
        }

        public void EsLargo()
        {
            if (NumeroPaginas > 300)
            {
                Console.WriteLine("Es Largo");
            }
            else
            {
                Console.WriteLine("NO es Largo");
            }
        }

    }

}
