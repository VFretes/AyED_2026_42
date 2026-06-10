namespace _4_PixelDreams
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la cantidad de participantes del torneo: ");
            int cantidad = int.Parse(Console.ReadLine());

            int[] puntajes = new int[cantidad];
            int participante = 1;
                for (int i = 0; i < puntajes.Length;  i++)
                {
                    Console.Write("Ingrese el puntaje del participante " + participante + ": ");
                    puntajes[i] = int.Parse(Console.ReadLine());
                    participante ++;    
                }
            Array.Sort(puntajes);
            Array.Reverse(puntajes);

            for (int i = 0; i < puntajes.Length; i++)
            {
                Console.WriteLine("Puesto " + (i+1) + ": " + puntajes[i] + " pts");
            }

            Console.WriteLine("¡PRIMER LUGAR: " + puntajes[0] + " pts!");
            Console.WriteLine("ÚLTIMO LUGAR: " + puntajes[puntajes.Length - 1] + " pts");
            Console.ReadKey();  
        }
    }
}
