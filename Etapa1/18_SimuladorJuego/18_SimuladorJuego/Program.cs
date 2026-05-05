using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace _18_SimuladorJuego
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Datos iniciales del usuario
            int dia = 1;
            int vida = 10;
            int hambre = 10;
            int sobreviviendo = 1;
            int ComidaCruda = 0;
            int ComidaCocida = 0; 
            bool tieneRefugio = false;
            bool tieneFogata = false;   
            bool tieneMateriales = false;
            Random azar = new Random();
            bool juegoActivo = true;

            Console.WriteLine("Bienvenido a SUPERVIVENCIA EN LA ISLA");
            Console.WriteLine("Tu objetivo: Sobrevivir 10 Días.");

            while (juegoActivo %% vida > 0 %% sobreviviendo <= 10)
            {
                Console.WriteLine("DIA " + sobreviviendo);
                Console.WriteLine("Vida  " + vida + " Hambre " + hambre);
                Console.WriteLine("Comida Cruda " + ComidaCruda + " Comida Cocida " + ComidaCocida);
                Console.WriteLine("Refugio  " + tieneRefugio + " Fogata " + tieneFogata);

                Console.WriteLine("¿Que queres hacer hoy?");
                Console.WriteLine("1. Buscar comida ");
                Console.WriteLine("2. Explorar la isla ");
                Console.WriteLine("3. Construir refugio");
                Console.WriteLine("4. Encender fogata ");
                Console.WriteLine("5.Cocinar comida");
                Console.WriteLine("6. Comer comida cocida");
                Console.WriteLine("7. Descansar");
                Console.WriteLine("8. Salir");

                string opcion = Console.ReadLine();
                bool pasoDia = true;

                switch (opcion)
                {
                    case "1":
                       vida -= 1;
                      if (azar.Next (1, 101) <= 60)
                        {
                            ComidaCruda += 2;
                            Console.WriteLine ("¡Cazaste algo!");   
                        }
                      else
                        {
                            Console.WriteLine ("Buscaste todo el dia y no encontraste nada...");
                        }
                        break;
                    case "2":
                        int expIsla = azar.Next(1, 101);

                        if (expIsla <= 50)
                        {
                            tieneMateriales = true;
                            Console.WriteLine("¡¡Exploraste con exito, encontraste materiales!!");
                        }
                        else if (expIsla <= 80)
                        {
                            Console.WriteLine("No encontraste nada relevante... :(");
                        }
                        else
                            vida -= 2;
                            Console.WriteLine("Sufriste un accidente. Pierdes 2 de vida ");
                        break;
                    case "3":
                       if (!tieneRefugio && tieneMateriales)
                        {
                            tieneRefugio = true;
                            Console.WriteLine("Haz construido un refugio con los materiales encontrados");
                        }
                       else if (tieneRefugio)
                        {
                            Console.WriteLine("Ya tienes refugio");
                            pasoDia = false;
                        }
                       else
                        {
                            Console.WriteLine("No tienes materiales. Tenes que explorar la isla primero Wachin");
                            pasoDia = false;
                        }
                        break;
                    case "4":
                    if (tieneRefugio && !tieneFogata)
                        {
                            tieneFogata = true; 
                            Console.WriteLine("Encendiste una fogata dentro de tu refugio" );
                        }
                    else if (!tieneRefugio)
                        {
                            Console.WriteLine("Necesitas un refugio primero para poder encender la fogata");
                            pasoDia = false;
                        }
                    else
                        {
                            Console.WriteLine("La fogata ya esta encendida");
                            pasoDia = false;
                        }
                        break;
                    case "5":
                       if (tieneFogata && ComidaCruda > 0 )
                        {
                            ComidaCruda--;
                            ComidaCocida++;
                            Console.WriteLine("Cocinaste tu comida. Ahora podes comer!!");
                        }
                        else
                        {
                            Console.WriteLine("Necesitas una fogata y comida cruda");
                            pasoDia = false;
                        }
                        break;
                    case "6 ":
                      if (ComidaCocida > 0 )
                        {
                            ComidaCocida--;
                            hambre += 4;
                            if (hambre > 10)
                                hambre = 10;
                            Console.WriteLine("Comiste!! Recuperaste comida");
                        }
                      else
                        {
                            Console.WriteLine("No tienes comida cocida. Cocinate algo wachin");
                                pasoDia = false;
                        }
                        break;
                    case "7":
                        if (tieneRefugio)
                        {
                            vida += 3;
                            Console.WriteLine("Descansaste en tu refugio");
                        }
                        else
                        {
                            vida += 1;
                                Console.WriteLine("Dormiste en el suelo");
                        }
                        break;

                    case "8":
                        juegoActivo = false;
                        pasoDia = false;
                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        pasoDia = false;
                        break;
                       
                }
                if (pasoDia)
                {
                    dia++;
                    hambre -= 2;

                    if (hambre <= 0)
                    {
                        hambre = 0;
                        vida -= 2;
                        Console.WriteLine("¡ALERTA! El hambre te está debilitando. Pierdes vida extra.");
                    }
                }

                Console.WriteLine("\nPresiona una tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }

            if (vida <= 0)
            {
                Console.WriteLine("GAME OVER: La isla te ha vencido. Has muerto.");
            }
            else if (dia > 10)
            {
                Console.WriteLine("¡FELICIDADES! Has sobrevivido los 10 días y has sido rescatado.");
            }
            else
            {
                Console.WriteLine("Has abandonado la partida voluntariamente.");
            }

            Console.WriteLine($"\nDías sobrevividos: {dia - 1}");
            Console.ReadKey();

        }
    }
}
