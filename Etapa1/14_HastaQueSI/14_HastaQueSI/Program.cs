namespace _14_HastaQueSI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("¿Desea terminar el programa?");
            string resp = "";

            while (resp != "SI")
            {
                Console.WriteLine("Respuesta Invalida");
                Console.WriteLine("¿Desea terminar el programa?");
                resp = Console.ReadLine();  
            }
            Console.WriteLine("Programa Finalizado");
            Console.ReadKey();  
        }
    }
}