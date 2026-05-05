namespace _17_MiPrimerMenu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bienvenido al programa.");

            string opcion = "";

            do
            {
                Console.WriteLine("--- Menú ---");
                Console.WriteLine("1. Ingresar Nombre");
                Console.WriteLine("2. Verificar edad");
                Console.WriteLine("3. calculadora ");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione: ");

                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese su nombre: ");
                        string nombre = Console.ReadLine();
                        Console.WriteLine("!!Hola " + nombre + " un gusto conocerte!!.");
                        break;

                    case "2":
                        Console.WriteLine("Ingrese su edad: ");
                        int edad = int.Parse(Console.ReadLine());   
                        if (edad >= 18)
                        {
                            Console.WriteLine("Eres mayor de edad. ");

                        }
                        else
                        {
                            Console.WriteLine("Eres menor de edad. ");
                        }
                        break;

                    case "3":
                        Console.WriteLine("Calculadora");
                        Console.Write("Ingrese el primer numero: ");
                        double n1 = double.Parse(Console.ReadLine());
                        Console.Write("Ingrese el segundo numero: ");
                        double n2 = double.Parse(Console.ReadLine());

                        Console.WriteLine("Suma: " + (n1 + n2 ));
                        Console.WriteLine("Resta: " + (n1 - n2));
                        Console.WriteLine("Multiplicación: " + (n1 * n2));

                        if (n2 != 0)
                        {
                            Console.WriteLine("División: " + (n1 / n2));

                        }
                        else
                        {
                            Console.WriteLine("No se puede dividir por cero");

                        }


                        break;

                    case "4":
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != "4");

            Console.ReadKey();
        }
    }
}
