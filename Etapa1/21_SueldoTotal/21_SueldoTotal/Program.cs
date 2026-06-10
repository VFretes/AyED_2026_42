using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21_SueldoTotal
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese las horas trabajas: ");
            double hora = double.Parse(Console.ReadLine());
            Console.Write("Ingrese el valor por hora: $");
            double valor = double.Parse(Console.ReadLine());
            double sueldo = hora * valor;
            Console.WriteLine("El sueldo total es: " + sueldo);
            Console.ReadKey();
        }
    }
}
