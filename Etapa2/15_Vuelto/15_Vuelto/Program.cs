using System;
namespace _15_Vuelto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el monto total de su compra: ");
            int total = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el dinero entregado: ");
            int monto = int.Parse(Console.ReadLine());

            if (monto < total)
            {
                Console.Write("El Dinero entregado no alcanza a cubrir el Monto total ");
            }
            else if (monto == total)
            {
                Console.Write("Pago exacto. No hay vuelto ");
            }
            else
            {
                int vuelto =  monto - total;
                if (vuelto >= 10000)
                {
                    int cant = vuelto / 10000;
                    vuelto = vuelto % 10000;
                    Console.WriteLine(cant + " Billetes de $10000");
                }
                if (vuelto >= 2000)
                {
                    int cant = vuelto / 2000;
                    vuelto = vuelto % 2000;
                    Console.WriteLine(cant + " Billetes de $2000");
                }
                if (vuelto >= 1000)
                {
                    int cant = vuelto / 1000;
                    vuelto = vuelto % 1000;
                    Console.WriteLine(cant + " Billetes de $1000");
                }
                if (vuelto >= 500)
                {
                    int cant = vuelto / 500;
                    vuelto = vuelto % 500;
                    Console.WriteLine(cant + " Billetes de $500");
                }
                if (vuelto >= 200)
                {
                    int cant = vuelto / 200;
                    vuelto = vuelto % 200;
                    Console.WriteLine(cant + " Billetes de $200");
                }
                if (vuelto >= 100)
                {
                    int cant = vuelto / 100;
                    vuelto = vuelto % 100;
                    Console.WriteLine(cant + " Billetes de $100");
                }
                if (vuelto >= 50)
                {
                    int cant = vuelto / 50;
                    vuelto = vuelto % 50;
                    Console.WriteLine(cant + " Billetes de $50");
                }
                if (vuelto >= 20)
                {
                    int cant = vuelto / 20;
                    vuelto = vuelto % 20;
                    Console.WriteLine(cant + " Billetes de $20");
                }
                if (vuelto >= 10)
                {
                    int cant = vuelto / 10;
                    vuelto = vuelto % 10;
                    Console.WriteLine(cant + " Billetes de $10");
                }
            }
            Console.ReadKey();  
        }
    }
}
