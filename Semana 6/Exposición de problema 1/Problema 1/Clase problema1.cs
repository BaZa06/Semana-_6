using System;

namespace Problema_1
{
    class LibrosBiblioteca
    {
        public string Titulo;
        public string Autor;
        public int AnioPublicacion;
        public bool Disponible;
    }

    class Programa
    {
        static LibrosBiblioteca[] libros = new LibrosBiblioteca[100];
        static int contadorLibros = 3;

        static void Main(string[] args)
        {
            libros[0] = new LibrosBiblioteca
            {
                Titulo = "Cien Años de Soledad",
                Autor = "Gabriel García Márquez",
                AnioPublicacion = 1967,
                Disponible = true
            };
            libros[1] = new LibrosBiblioteca
            {
                Titulo = "Don Quijote de la Mancha",
                Autor = "Miguel de Cervantes",
                AnioPublicacion = 1605,
                Disponible = true
            };
            libros[2] = new LibrosBiblioteca
            {
                Titulo = "La Sombra del Viento",
                Autor = "Carlos Ruiz Zafón",
                AnioPublicacion = 2001,
                Disponible = true
            };

            // Ejemplo de agregar un libro
            AgregarLibro();
        }

        static void AgregarLibro()
        {
            if (contadorLibros >= libros.Length)
            {
                Console.WriteLine("No hay espacio para más libros.");
                return;
            }

            LibrosBiblioteca nuevoLibro = new LibrosBiblioteca();

            Console.WriteLine("Ingrese el título del libro:");
            nuevoLibro.Titulo = Console.ReadLine();
            Console.WriteLine("Ingrese el autor del libro:");
            nuevoLibro.Autor = Console.ReadLine();
            Console.WriteLine("Ingrese el año de publicación del libro:");
            nuevoLibro.AnioPublicacion = int.Parse(Console.ReadLine());
            nuevoLibro.Disponible = true;

            libros[contadorLibros] = nuevoLibro;
            contadorLibros++;
            Console.WriteLine("Libro agregado correctamente.");
        }
    }
}
