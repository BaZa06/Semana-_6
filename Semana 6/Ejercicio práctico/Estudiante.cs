using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_práctico
{
    internal class Estudiante
    {
        public string Nombre;
        public int Edad;

        public void Mostrar()
        {
            Console.WriteLine ($"El nombre del estudiante es: {Nombre}");
            Console.WriteLine ($"La edad del estudiante es: {Edad}");

        }
    }
}
