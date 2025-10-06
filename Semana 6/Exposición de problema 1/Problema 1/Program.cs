using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problema_1
{
    internal class Program
    {
        static string Menú(string selecciónOpción)
        {
            Console.WriteLine("Bienvenido a la biblioteca virtual");
            Console.WriteLine("Seleccione una opción: ");
            Console.WriteLine("1. Agregar libro");
            Console.WriteLine("2. Buscar libro");
            Console.WriteLine("3. Prestar libro");
            Console.WriteLine("4. Devolver");
            Console.WriteLine("5. Salir");
            selecciónOpción = Console.ReadLine();
            return selecciónOpción;
        }
        // Corrige la función para que solo devuelva la disponibilidad actualizada
        static bool PrestamoLibro(bool disponibilidad)
        {
            if (disponibilidad)
            {
                Console.WriteLine("El libro ha sido prestado con éxito.");
                return false;
            }
            else
            {
                Console.WriteLine("El libro no está disponible para préstamo.");
                return disponibilidad;
            }
        }

        static bool devolverLibro (string título, string autor, int anio_Publicacion, bool disponibilidad)
        {
            if (disponibilidad == false)
            {
                disponibilidad = true;
                Console.WriteLine("El libro ha sido devuelto con éxito.");
            }
            else
            {
                Console.WriteLine("El libro no estaba prestado.");
            }
            return disponibilidad;
        }

        static string mostrarInfoLibro(string título, string autor, int anio_Publicacion, bool disponibilidad)
        {
            string infoLibro = $"Título: {título}, Autor: {autor}, Año de Publicación: {anio_Publicacion}, Disponibilidad: {(disponibilidad ? "Disponible" : "No Disponible")}";
            return infoLibro;
        }
    }
}