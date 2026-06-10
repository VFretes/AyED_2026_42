namespace _3_HotSale
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de productos vendidos durante el Hot Sale: ");
            int cantidad = int.Parse(Console.ReadLine());

            if (cantidad <= 0)
            {
                Console.WriteLine("No se ingresaron ventas válidas.");
                return;
            }

            double precioMasAlto = 0;
            double precioMasBajo = 0;

            for (int i = 0; i < cantidad; i++)
            {
                Console.Write("Ingrese el precio del producto: ");
                double precioActual = double.Parse(Console.ReadLine());
                if (i == 0)
                {
                    precioMasAlto = precioActual;
                    precioMasBajo = precioActual;
                }
                else
                {
                    if (precioActual > precioMasAlto)
                    {
                        precioMasAlto = precioActual;
                    }

                    if (precioActual < precioMasBajo)
                    {
                        precioMasBajo = precioActual;
                    }
                }
            }

            Console.WriteLine("Producto más caro: " + precioMasAlto);
            Console.WriteLine("Producto más económico: " + precioMasBajo);

            Console.ReadKey();
        }
    }
}
