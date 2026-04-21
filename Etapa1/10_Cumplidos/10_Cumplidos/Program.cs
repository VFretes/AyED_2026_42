namespace _10_Cumplidos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese su edad: ");
            int edad = int.Parse(Console.ReadLine());
            int contador = 1;
            while (contador <= edad)
            {
                Console.WriteLine("Años cumplidos: " + contador);
                contador = contador + 1;
            }
            Console.ReadKey (); 
        }
    }
}
