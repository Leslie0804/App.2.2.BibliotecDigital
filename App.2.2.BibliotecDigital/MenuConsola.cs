using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App._2._2.BibliotecDigital    
{
        public class MenuConsola
        {
            private Biblioteca biblioteca;

            public MenuConsola(Biblioteca biblioteca)
            {
                this.biblioteca = biblioteca;
            }

            public void MostrarMenu()
            {
                int opcion;
                do
                {
                Console.WriteLine("==========================================");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("║   ===  BIBLIOTECA DIGITAL  ===         ║");
                Console.ResetColor();
                Console.WriteLine("║ 1. Registrar Material                  ║");
                Console.WriteLine("║ 2. Dar de Baja Material                ║");
                Console.WriteLine("║ 3. Checar Inventario                   ║");
                Console.WriteLine("║ 4. Buscar Material                     ║");
                Console.WriteLine("║ 5. Actualizar Stock                    ║");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("║ 6. Salir                               ║");
                Console.ResetColor();
                Console.WriteLine("==========================================");
                Console.WriteLine();
                Console.Write("Ingrese el número de la opción deseada: ");

                    opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            Console.Clear();
                            MenuRegistrarMaterial();
                            break;
                        case 2:
                            Console.Clear();
                            biblioteca.BajaMaterial();
                            break;
                        case 3:
                            Console.Clear();
                            MenuInventario();
                            break;
                        case 4:
                            Console.Clear();
                            biblioteca.BuscarMaterial();
                            break;
                        case 5:
                            Console.Clear();
                            biblioteca.ActualizarStockMaterial();
                            break;
                        case 6:
                            Console.WriteLine("Saliendo del sistema. ¡Hasta luego!");
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                            break;
                    }
                } while (opcion != 6);
            }

            private void MenuRegistrarMaterial()
            {
                Console.WriteLine("=== REGISTRAR MATERIAL ===");
                Console.WriteLine("1. Registrar Libro");
                Console.WriteLine("2. Registrar Revista");
                Console.WriteLine("3. Volver");
                Console.Write("Seleccione una opción: ");

                int opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Clear();
                        biblioteca.AltaLibro();
                        break;
                    case 2:
                        Console.Clear();
                        biblioteca.AltaRevista();
                        break;
                    case 3:
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }

            private void MenuInventario()
            {
                int opcion;
                do
                {
                    Console.WriteLine("=== INVENTARIO ===");
                    Console.WriteLine("1. Ver todo el inventario");
                    Console.WriteLine("2. Volver");
                    Console.Write("Seleccione una opción: ");

                    opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            Console.Clear();
                            biblioteca.ConsultarInventario();
                            break;
                        case 2:
                            Console.Clear();
                            break;
                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }
                } while (opcion != 2);
            }
        }
    }
