using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App._2._2.BibliotecDigital
{
    public abstract class Material
    {
        public int Id { get; private set; }
        public string Título { get; private set; }
        public int Año { get; private set; }
        public int Stock { get; private set; }
        public string Tipo { get; protected set; }

        private static int contador = 1;

        public Material(string titulo, int año, int stock)
        {
            Id = contador++;
            Título = titulo;
            Año = año;
            Stock = stock;
        }

        public void ActualizarStock(int cantidad)
        {
            Stock += cantidad;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Tipo: {Tipo}");
            Console.WriteLine($"Título: {Título}");
            Console.WriteLine($"Año: {Año}");
            Console.WriteLine($"Stock: {Stock}");
        }
    }
}
