using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace App._2._2.BibliotecDigital
{
    public class Biblioteca
    {
        // Lista de materiales del sistema
        private List<Material> materiales;

        public Biblioteca()
        {
            materiales = new List<Material>();
        }

        // Método auxiliar para leer enteros de forma segura
        private int LeerEntero(string mensaje)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine(mensaje);
                    return int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Debe ingresar un número válido. Intente nuevamente.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: El número es demasiado grande. Intente nuevamente.");
                }
            }
        }

        // Método para registrar un libro
        public void AltaLibro()
        {
            Console.WriteLine("=== REGISTRAR LIBRO ===");
            Console.WriteLine("Ingrese el título del libro:");
            string titulo = Console.ReadLine();
            Console.WriteLine("Ingrese el autor del libro:");
            string autor = Console.ReadLine();
            Console.WriteLine("Ingrese el género del libro (Novela, Ciencia Ficción, Historia, etc.):");
            string genero = Console.ReadLine();
            int anio = LeerEntero("Ingrese el año de publicación:");
            int paginas = LeerEntero("Ingrese el número de páginas:");
            int stock = LeerEntero("Ingrese la cantidad en stock:");

            Libro libro = new Libro(titulo, autor, genero, anio, stock, paginas);
            materiales.Add(libro);
            Console.WriteLine($"Se ha añadido el libro: {titulo}");
            Thread.Sleep(1000);
            Console.Clear();
        }

        // Método para registrar una revista
        public void AltaRevista()
        {
            Console.WriteLine("=== REGISTRAR REVISTA ===");
            Console.WriteLine("Ingrese el título de la revista:");
            string titulo = Console.ReadLine();
            int anio = LeerEntero("Ingrese el año de publicación:");
            int numeroEdicion = LeerEntero("Ingrese el número de edición:");
            Console.WriteLine("Ingrese el mes de publicación:");
            string mes = Console.ReadLine();
            int stock = LeerEntero("Ingrese la cantidad en stock:");

            Revista revista = new Revista(titulo, anio, numeroEdicion, mes, stock);
            materiales.Add(revista);
            Console.WriteLine($"Se ha añadido la revista: {titulo}");
            Thread.Sleep(1000);
            Console.Clear();
        }

        // Método para dar de baja un material por ID
        public void BajaMaterial()
        {
            int id = LeerEntero("Ingrese el ID del material a dar de baja:");

            Material materialABorrar = materiales.Find(m => m.Id == id);
            if (materialABorrar != null)
            {
                materiales.Remove(materialABorrar);
                Console.WriteLine("Material dado de baja correctamente.");
                Thread.Sleep(1000);
                Console.Clear();
            }
            else
            {
                Console.WriteLine("Material no encontrado.");
            }
        }

        // Método para consultar todo el inventario
        public void ConsultarInventario()
        {
            if (materiales.Count == 0)
            {
                Console.WriteLine("No hay materiales registrados en el inventario.");
                return;
            }

            Console.WriteLine("=== INVENTARIO DE LA BIBLIOTECA ===");
            foreach (Material m in materiales)
            {
                m.MostrarInformacion();
                Console.WriteLine("----------------------");
            }
        }

        // Método para buscar material por título
        public void BuscarMaterial()
        {
            Console.WriteLine("Ingrese el término de búsqueda (título):");
            string termino = Console.ReadLine().ToLower();

            var resultados = materiales.Where(m => m.Título.ToLower().Contains(termino)).ToList();

            if (resultados.Count == 0)
            {
                Console.WriteLine("No se encontraron materiales con ese término.");
                Thread.Sleep(2000);
                return;
            }

            Console.WriteLine($"=== RESULTADOS DE BÚSQUEDA ({resultados.Count}) ===");
            foreach (Material m in resultados)
            {
                m.MostrarInformacion();
                Console.WriteLine("----------------------");
            }
        }

        // Método para clasificar libros por género
        /*
        public void ClasificarLibros()
        {
            Console.WriteLine("Ingrese el género para filtrar (Novela, Ciencia Ficción, Historia, etc.):");
            string genero = Console.ReadLine().ToLower();

            var libros = materiales
                .OfType<Libro>()
                .Where(l => l.Género.ToLower().Contains(genero))
                .ToList();

            if (libros.Count == 0)
            {
                Console.WriteLine("No se encontraron libros con ese género.");
                return;
            }

            Console.WriteLine($"=== LIBROS DE GÉNERO '{genero.ToUpper()}' ({libros.Count}) ===");
            foreach (Libro libro in libros)
            {
                libro.MostrarInformacion();
                Console.WriteLine("----------------------");
            }
        }
        */

        // Método para actualizar stock de un material
        public void ActualizarStockMaterial()
        {
            int id = LeerEntero("Ingrese el ID del material:");
            Material material = materiales.Find(m => m.Id == id);
            if (material == null)
            {
                Console.WriteLine("Material no encontrado.");
                return;
            }
            int cantidad = LeerEntero("Ingrese cantidad a agregar o quitar:");
            
            // Validar que el stock no sea negativo
            if (material.Stock + cantidad < 0)
            {
                Console.WriteLine($"Error: No se puede reducir el stock. Stock actual: {material.Stock}, Cantidad solicitada: {cantidad}");
                Console.WriteLine("El stock resultante sería negativo.");
                Thread.Sleep(2000);
                return;
            }
            
            material.ActualizarStock(cantidad);
            Console.WriteLine("Stock actualizado correctamente.");
            Thread.Sleep(1000);
            Console.Clear();
        }

        // Método para listar solo libros
        /*
        public void ListarLibros()
        {
            var libros = materiales.OfType<Libro>().ToList();

            if (libros.Count == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            Console.WriteLine("=== LISTA DE LIBROS ===");
            foreach (Libro libro in libros)
            {
                libro.MostrarInformacion();
                Console.WriteLine("----------------------");
            }
        }

        // Método para listar solo revistas
        public void ListarRevistas()
        {
            var revistas = materiales.OfType<Revista>().ToList();

            if (revistas.Count == 0)
            {
                Console.WriteLine("No hay revistas registradas.");
                return;
            }

            Console.WriteLine("=== LISTA DE REVISTAS ===");
            foreach (Revista revista in revistas)
            {
                revista.MostrarInformacion();
                Console.WriteLine("----------------------");
            }
         }
        */

    }
}
