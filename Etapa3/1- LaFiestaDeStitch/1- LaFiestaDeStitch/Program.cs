namespace _1__LaFiestaDeStitch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("che Lilo ¿Cuantos aliens están invitados a la fiesta??");
            int invitados = int.Parse(Console.ReadLine());

            double[] consumos = new double[invitados];
            double total = 0;

            for (int i = 0; i < invitados; i++)
            {
                Console.WriteLine($"Ingrese comida para el invitado {i}:");
                int ingreso = int.Parse(Console.ReadLine());

                while (ingreso < 1 || ingreso > 100)
                {
                    Console.WriteLine("Error. Ingrese un valor entre 1 y 100:");
                    ingreso = int.Parse(Console.ReadLine());
                }

                consumos[i] = ingreso;
                total += ingreso;
            }

            double promedio = total / invitados;
            Console.WriteLine("El promedio de comida es: " + promedio);

            Console.ReadKey();
        }
    }
}
