using Ejercicio_práctico.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_práctico
{
    internal class Program
    {
        class Triangulo
        {
            private int lado1, lado2, lado3;

            public Triangulo(int lado1, int lado2, int lado3)
            {
                this.lado1 = lado1;
                this.lado2 = lado2;
                this.lado3 = lado3;
            }
            public void Equilatero()
            {  
                if (lado1 == lado2 && lado1 == lado3)
                {
                    Console.WriteLine("El triángulo es equilátero.");

                }
                else
                {
                    Console.WriteLine("El triángulo no es equilátero.");
                }
            }
            static void Main(string[] args)
            {
                Triangulo trian = new Triangulo(8, 5, 3); //Instanciando la clase Triángulo

                Estudiante est1 = new Estudiante(); //Instanciando la clase Estudiante
                Auto auto = new Auto();
                trian.Equilatero(); //los parentesis indican que es un constructor
                trian.lado1 = 15; //Se asigna a trave del objeto lado,
                trian.lado2 = 8;
                trian.lado3 = 1;
                trian.Equilatero();
                est1.Nombre = "Carlos"; //Se asigna a trave del objeto Nombre,
                est1.Edad = 20;
                est1.Mostrar(); //Llamando al método Mostrar
                auto.marca = "Porche";
                auto.anno = 2026;
                auto.Imprimir();
                Console.ReadKey(); //Para que haga una pausa al terminar
            } 

        }
    }
}
