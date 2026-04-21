namespace _13_HastaN
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese un Numero entero: ");
            int n = int.Parse(Console.ReadLine());

            int cont = 1;
            while (cont <= n)
            {
                if (cont % 2 == 0 )
                {
                    Console.WriteLine(cont);
                }
                cont = cont + 1;
            }
            Console.ReadKey();  
        }
    }
}
