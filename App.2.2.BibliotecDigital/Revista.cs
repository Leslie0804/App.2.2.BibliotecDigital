using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App._2._2.BibliotecDigital
{
    // Clase Revista que hereda de Material
    public class Revista : Material
    {
        public int NumeroEdicion { get; private set; }
        public string Mes { get; private set; }

        public Revista(string titulo, int anio, int numeroEdicion, string mes, int stock)
            : base(titulo, anio, stock)
        {
            NumeroEdicion = numeroEdicion;
            Mes = mes;
            Tipo = "Revista";
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Número de Edición: {NumeroEdicion}");
            Console.WriteLine($"Mes: {Mes}");
        }
    }
}
