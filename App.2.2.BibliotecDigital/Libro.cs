using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App._2._2.BibliotecDigital
{
    // Clase Libro que hereda de Material
    public class Libro : Material
    {
        public string Autor { get; private set; }
        public string Género { get; private set; }  // Clasificación del libro
        public int Paginas { get; private set; }

        public Libro(string titulo, string autor, string genero, int anio, int stock, int paginas)
            : base(titulo, anio, stock)
        {
            Autor = autor;
            Género = genero;
            Paginas = paginas;
            Tipo = "Libro";
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Género: {Género}");
            Console.WriteLine($"Páginas: {Paginas}");
        }
    }
}
