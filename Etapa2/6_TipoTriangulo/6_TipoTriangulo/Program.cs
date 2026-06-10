using System;
namespace _6_TipoTriangulo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el primer grado: ");
            double lado1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo grado: ");
            double lado2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el tercer grado: ");
            double lado3 = double.Parse(Console.ReadLine());


            if (lado1 + lado2 > lado3 && lado1 + lado3 > lado2 && lado2 + lado3 > lado1)
            {
                Console.WriteLine("Se puede formar un tringulo... ");
                if (lado1 == lado2 && lado2 == lado3)
                {
                    Console.Write("Su triagunlo es Equilatero ");
                }
                else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
                {
                    Console.Write("Su triagunlo es Isóceles  ");

                }
            }
            else
            {
                Console.Write("Su triagunlo es Escaleno ");

            }

            Console.ReadKey();

        }
    }
}