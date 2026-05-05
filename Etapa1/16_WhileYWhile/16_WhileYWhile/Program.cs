using System;

class Program
{
    static void Main()
    {
        int n;

        Console.WriteLine("Impares:");
        n = 0;
        while (i <= 100)
        {
            if (i % 2 != 0)
                Console.Write(n + " ");
            n++; 
        }

        Console.WriteLine("Pares:");
        n = 0;
        while (n <= 100)
        {
            if (n % 2 == 0)
                Console.Write(n + " ");
            n++;
        }

        Console.WriteLine("0 a 100:");
        n = 0;
        while ( n <= 100)
        {
            Console.Write(n + " ");
            n++;
        }

        Console.WriteLine("100 a 0:");
        i = 100;
        while ( i >= 0)
        {
            Console.Write(n + " ");
            n--;
        }


        Console.WriteLine("Múltiplos de 3:");
        n = 0;
        while (n <= 100)
        {
            if (n % 3 == 0)
                Console.Write(n + " ");
            n++;
        }


        Console.WriteLine("Múltiplos de 2 y 3:");
        n = 0;
        while (n <= 100)
        {
            if (    n % 2 == 0 && n % 3 == 0)
                Console.Write(n + " ");
            n++;
        }

        Console.ReadKey();
    }
}