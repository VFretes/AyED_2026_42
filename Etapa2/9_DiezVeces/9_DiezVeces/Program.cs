namespace _9_DiezVeces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese una palabra: ");
            string palabra = Console.ReadLine();
            int contador = 0;   
            while (contador <10)
            {
                Console.WriteLine(palabra);
                contador = contador + 1;    

            }
            Console.ReadKey();  
        }
    }
}
