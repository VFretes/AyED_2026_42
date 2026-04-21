using System;
using System.Collections.Generic;  
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9_CelciusFarenheit
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese su Grado Celcius: ");
            Double celcius = Double.Parse(Console.ReadLine());
            Double Kelvin = celcius + 273.15;
            Double Fahrenheit = celcius * 1.8 + 32;
            Console.WriteLine("Grado Celcius a Grados Kelvin: " + Kelvin);
            Console.WriteLine("Grado Celcius a Grados Fahrenheit: " + Fahrenheit);

            Console.ReadKey();


        }
    }
}
