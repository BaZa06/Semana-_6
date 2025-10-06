using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_práctico.Modelos
{
    internal class Auto
    {
        public string marca;
        public int anno;

        public void Imprimir()
        {
            Console.WriteLine($"La mamra del auto es: " + marca);
            Console.WriteLine($"El año del auto es:" + anno);
        }
    }
}
