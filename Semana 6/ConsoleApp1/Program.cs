using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        //Desarrollar un programa que tenga una clase que represente un Cuadrado y tenga los siguientes métodos:
        //ingresar valor a su lado, imprimir su perímetro y su superficie.

        class Cuadrado
        {
            private int perímetro, superficie;

            public Cuadrado(int perímetro, int superficie)
            {
                this.perímetro = perímetro;
                this.superficie = superficie;


            }
            public void Cuadrado(perímetro, superficie)
            {
                perímetro = 0;
                perímetro = lado1 + lado2 + lado3 + lado4;
                Console.WriteLine($"El premímetro del cuadrado es: " + perímetro);
                Console.ReadKey(); //El console readkey se usa para que la consola no se cierre automáticamente

                superficie = 0;
                superficie = lado1 ^ 2;
                Console.WriteLine($"La superfice del cuadrado es de: " + superficie);

            }


            2
            static void Main(string[] args)
            {
                Console.WriteLine("Ingrese el valor del primer lado: ");
                lado1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el valor del segundo lado: ");
                lado2 = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el valor del tercer lado: ");
                lado3 = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el valor del cuarto lado: ");
                lado4 = int.Parse(Console.ReadLine());


            }
        }

    }
}
