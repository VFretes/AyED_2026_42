using System.CodeDom.Compiler;

namespace _1_Passsword
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Console.WriteLine("Ingrese su contraseña");
           string contra1 = Console.ReadLine();
            string contra = "hola";

            if (contra.ToLower() == contra1.ToLower())
            {

                Console.Write("Contraseña correcta");
            }
            else { Console.Write("Contraseña incorrecta "); 
            } 
            Console.ReadKey();  
        }
    }
}
