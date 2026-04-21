using System.ComponentModel.Design;

namespace _2_ParOImpar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un numero: ");
            int num = int.Parse(Console.ReadLine());   
            if (num % 2 == 0)
            {
                Console.Write("Su numero es par "); }
            else { Console.Write("Su numero es impar"); }
            Console.ReadKey();  
               
        }
    }
}
