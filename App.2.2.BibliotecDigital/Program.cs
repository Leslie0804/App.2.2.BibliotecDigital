using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App._2._2.BibliotecDigital
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Biblioteca biblioteca = new Biblioteca();
            MenuConsola menu = new MenuConsola(biblioteca);
            menu.MostrarMenu();
        }
    }
}