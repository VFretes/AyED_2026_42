namespace _12_FizzBuzz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 1;
            while (num <= 100 )
            {
               if (num %  3 == 0 && num % 5 == 0 )
                {
                    Console.WriteLine("fizzbuzz");
                }
               else if (num % 3 == 0 )
                {
                    Console.WriteLine("fizz");
                }
                else if (num % 5 == 0)
                {
                    Console.WriteLine("buzz");
                }
               else
                { 
                        Console.WriteLine(num);
                   
                }
                num = num + 1;
            }
            Console.ReadKey();  
        }
    }
}
