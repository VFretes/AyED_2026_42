namespace _0_CargandoEdades
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] edades = new int[5];

            for (int i = 0; i < edades.Length; i++)
            {
                Console.WriteLine ("Ingrese la edad del estudiante: ");
                edades[i] = int.Parse (Console.ReadLine()); 
            }
            Console.WriteLine("Las edades cargadas son:");

            for (int i = 0; i < edades.Length;i++)
            {
                Console.WriteLine (edades[i]);
            }
            Console.ReadKey();  
        }
    }
}
