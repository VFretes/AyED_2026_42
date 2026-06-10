namespace _5_CentroPM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] vidasPokemones = new int[6];
            int CantidadCargados = 0;

            Random random = new Random();   
            bool salir = false; 
            
            while (salir == false)
            {
                Console.WriteLine("Centro de Atención Poké-Remedio");
                Console.WriteLine("Pokemones atendidos actualmente: " + CantidadCargados + " /6");
                Console.WriteLine("");
                Console.WriteLine("1_Cargar un nuevo pokémon");
                Console.WriteLine("2_Mostrar la vida de todos los pokemones");
                Console.WriteLine("3_Curar un pokémon");
                Console.WriteLine("4_Dañar un pokémon");
                Console.WriteLine("5_Curar a todos los pokemones");
                Console.WriteLine("6_Mostrar pokemones debilitados");
                Console.WriteLine("7_Mostrar el pokémon con mayor vida");
                Console.WriteLine("8_Mostrar el pokémon con menor vida");
                Console.WriteLine("9_Calcular promedio de vida del equipo");
                Console.WriteLine("10_Ordenar pokemones por vida de menor a mayor");
                Console.WriteLine("11_Ordenar pokemones por vida de mayor a menor");
                Console.WriteLine("12_Simular ataque enemigo a todo el equipo");
                Console.WriteLine("13_Salir");

                int opcion = int.Parse(Console.ReadLine());
                Console.Clear();

               switch (opcion)
                {
                    case 1:
                        if (CantidadCargados < 6)
                        {
                            Console.Write("Ingrese la vida del Pokémon (0 a 100): ");
                            int vidaIngresada = int.Parse(Console.ReadLine());
                            if (vidaIngresada >= 0 && vidaIngresada  <= 100)
                            {
                                vidasPokemones[CantidadCargados] = vidaIngresada;
                                Console.WriteLine("Pokémon registrado en la posición: " + CantidadCargados);
                                CantidadCargados++;
                            }
                            else
                            {
                                Console.WriteLine("Error: La vida debe estar entre 0 y 100");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se pueden registrar más pokemones. El centro esta lleno");
                        }

                    break;
                    case 2:
                        if (CantidadCargados > 0)
                        {
                            Console.WriteLine("Lista de Pokemones atendidos: ");
                            for (int i = 0; i < CantidadCargados; i++)
                            {
                                Console.WriteLine("Pokémon " + (i+1) + " Vida: " + vidasPokemones[i]);
                            } 
                        }
                        else
                        {
                            Console.WriteLine("No hay pokemones registrados en el sistema");
                        }
                    break;
                    case 3:
                        if (CantidadCargados > 0 )
                        {
                            Console.WriteLine("Ingrese la posición del pokémon a curar (0 a " + (CantidadCargados - 1) + "): ");
                            int Curar = int.Parse (Console.ReadLine()); 

                            if ( Curar >= 0 %% Curar < CantidadCargados)
                            {
                                Console.WriteLine("Ingrese los puntos de vida a recuperar");
                                int Pcurar = int.Parse (Console.ReadLine());

                                vidasPokemones[Pcurar] = vidasPokemones[Curar] + Pcurar;
                                if (vidasPokemones[Curar] > 100 )
                                {
                                    vidasPokemones[Curar] = 100;
                                }
                                Console.WriteLine("El Pokémon fue curado. Vida actual: " + vidasPokemones[Curar]);
                            }
                            else
                            {
                                Console.WriteLine("Error: Posición inválida.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay ningún Pokémon registrado para curar");
                        }
                    break;
                    case 4:
                        if (CantidadCargados > 0 )
                        {
                            Console.WriteLine("Ingrese la posición del pokémon atacado(0 a " + (CantidadCargados - 1) + "): ");
                            int Dañar = int.Parse (Console.ReadLine()); 

                            if (Dañar >= 0 )

                        }
                        break;
                    case 5:
                        break;
                   

                }

            }
        }

    }
}
