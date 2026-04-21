using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _10_CuentaRegresiva
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un numero entero: ");
            int num = int.Parse(Console.ReadLine());    
            while (num >= 0)
            {
                Console.WriteLine(num);
               num = num - 1 ;
            }
            Console.ReadKey (); 
        }
    }
}
