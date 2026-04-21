namespace _3_BecasJuanPedro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese su edad: ");
            int edad = int.Parse(Console.ReadLine());
            Console.Write("introduce sus ingresos actuales: ");
            double ingresos = double.Parse(Console.ReadLine());

            if (edad > 19 && 100000 <= ingresos || edad < 19 && ingresos == 0 || edad == 19 && ingresos <= 50000)
            {
                Console.WriteLine("Ustede puede tener la beca JuanPedro");
            }
            else
            {
                Console.WriteLine("Usted puede tener la beca JuanPedro");

            }
             Console.ReadKey ();    

        }
    }
}
