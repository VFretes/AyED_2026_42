namespace _2_VueltasAClases
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Che Phineas ¿Cuantas pruebas hubo en la materia?");
            int pruebas = int.Parse(Console.ReadLine());

            Console.WriteLine("Che Ferb ¿Cuantos Tps tuvieron?");
            int tp = int.Parse(Console.ReadLine());

            double[] notaPrueba = new double[pruebas];
            double[] notaTps = new double[tp];  

            double sumaprueba = 0;

            for (int i = 0; i < pruebas; i++)
            {
                Console.Write("Ingrese la nota de examen: ");
                notaPrueba[i] = double.Parse(Console.ReadLine());
                sumaprueba += notaPrueba[i];
            } 
            double promedioPruebas = sumaprueba / pruebas;

            int sumaTPS = 0;
            for (int i = 0;i < tp; i++)
            {
                Console.Write("Ingrese la nota del TP: ");
                notaTps[i] = double.Parse(Console.ReadLine());

                if (notaTps[i] >= 6 )
                {
                    sumaTPS++;
                }
            }
            double porcentajeAprobado = (sumaTPS * 100.0) / tp;

            Console.WriteLine($"Promedio de exámenes: " + promedioPruebas);
            Console.WriteLine($"Porcentaje de TPs aprobados: " + porcentajeAprobado);

            if (promedioPruebas >= 6 && porcentajeAprobado >= 75)
            {
                Console.WriteLine("¡Aprobados! ¡Ya sé qué vamos a hacer hoy!");
            }
            else
            {
                Console.WriteLine("No aprobados. Motivos:");

                if (promedioPruebas < 6)
                {
                    Console.WriteLine(" El promedio de pruebas es menor a 6.");
                }
                if (porcentajeAprobado < 75)
                {
                    Console.WriteLine("No llegaron al 75% de TPs aprobados.");
                }
            }

            Console.WriteLine("Presione cualquier tecla para salir...");
            Console.ReadKey();


        }
    }
}
