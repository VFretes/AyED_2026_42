using System;
namespace _7_MonedasDelNivel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("¿Cuantas Monedas Doradas tiene? ");
            int dora = int.Parse(Console.ReadLine());
            Console.Write("¿Cuantas Monedas Plateadas tiene? ");
            int plata  = int.Parse(Console.ReadLine());

            int puntaje = (dora * 10) + (plata * 2);

            if (puntaje < 50 )
            {
                Console.Write("Nivel insuficiente");
            }
            else if (puntaje >= 50 && puntaje <= 90 )
            {
                Console.Write("Nivel superado");
            }
            else
            {
                Console.Write("Nivel completado con bonus");
            }
            Console.ReadKey();  
        }
    }
}
