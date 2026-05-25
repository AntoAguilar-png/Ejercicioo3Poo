using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio8
{
    internal class MostrarUsuario
    {
        public static void MostrarUsuarios()
        {
            var Usuario1 = new Usuario();

            Usuario1.nombreusuario = "Juan";
            Usuario1.password = 123456789;
            Usuario1.email = "juan@gmail.com";

            Console.WriteLine("---- USUARIO ----");
            Console.WriteLine("Nombre de usuario: " + Usuario1.nombreusuario);
            Console.WriteLine("Password: " + Usuario1.password);
            Console.WriteLine("Email: " + Usuario1.email);

            Console.WriteLine();

            Usuario1.cambiarPassword(123456789, 987654321);

            Console.WriteLine("Nueva password: " + Usuario1.password);

            Console.ReadKey();
        }
    }
}
