using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8_Dimensiondeesfera
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese un radio: ");
            float radio = float.Parse(Console.ReadLine());
            float Superficie = 4 * 3.1416 * radio * radio;
            float Volumen = (4 / 3) * 3.1416 * radio * radio * radio;
            Console.WriteLine("La Superficie es: " + Superficie);
            Console.WriteLine("El Volumen es: " + Volumen);

            Console.ReadKey();

        }
    }
}
