using System;

namespace _4_EstadoDeAgua
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la temperatura en grados Celsius: ");
            int temp = int.Parse(Console.ReadLine());

            if (temp <= 0)
            {
                Console.Write("Se congela ");
            }
            else if (temp >= 100)
            {
                Console.Write("Hierve");
            }
            else
            {
                Console.Write("Está en estado líquido");
            }

            Console.ReadKey();
        } 
    } 
} 