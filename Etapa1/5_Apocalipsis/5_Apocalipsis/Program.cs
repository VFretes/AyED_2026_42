using System;
namespace _5_Apocalipsis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string SI = "si";
            int contador = 0;

            Console.WriteLine("¿Tiene un refugio? (si/no)");
            string refu = Console.ReadLine();

            Console.WriteLine("¿Tiene comida? (si/no)");
            string comi = Console.ReadLine();

            Console.WriteLine("¿Tiene un bate? (si/no)");
            string bate = Console.ReadLine();

            Console.WriteLine("¿Tiene agua? (si/no)");
            string agua = Console.ReadLine();

            Console.WriteLine("¿Tiene una mochila? (si/no)");
            string mochila = Console.ReadLine();

            Console.WriteLine("¿Tiene un botiquin? (si/no)");
            string boti = Console.ReadLine();

            // Evaluación de condiciones
            if ((refu.ToLower() == SI) || (mochila.ToLower() == SI))
            {
                contador = contador + 1;
            }

            if ((comi.ToLower() == SI) || (agua.ToLower() == SI))
            {
                contador = contador + 1;
            }

            if ((bate.ToLower() == SI) || (boti.ToLower() == SI))
            {
                contador = contador + 1;
            }

            // Resultado final
            if (contador >= 2)
            {
                Console.WriteLine("Sobreviviras al apocalipsis.");
            }

            if (contador <= 1)
            {
                Console.WriteLine("No sobreviviras al apocalipsis.");
            }

            Console.ReadKey();
        }
    }
}
