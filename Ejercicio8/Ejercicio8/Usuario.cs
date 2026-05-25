using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio8
{
    public class Usuario
    {
        private string NombreUsuario;
        private int Password;
        private string Email;

        public string nombreusuario
        {
            get {  return NombreUsuario; }
            set { NombreUsuario = value; }
        }

        public int password
        {
            get { return Password; }
            set { Password = value; }
        }

        public string email
        {
            get { return Email; }
            set { Email = value; }
        }

        public Usuario() 
        {

        }
        public void cambiarPassword(int antigua, int nueva)
        {
            if (antigua == Password)
            {
                Password = nueva;
                Console.WriteLine("Contraseña Actualizada");
            }
            else
            {
                Console.WriteLine("Contraseña Antigua Incorrecta");
            }
        }
    }
}
