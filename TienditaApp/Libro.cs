using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TienditaApp
{
    internal class Libro : Producto
    {
        public string Autor { get; set; }
        public string Genero { get; set; }
        public int NumeroPaginas { get; set; }
        public string Idioma { get; set; }

        public Libro(string nombre, float precio, int stock, int id,
            string autor, string genero, int numeroPaginas, string idioma)
            : base(nombre, precio, stock, id)
        {
            this.Autor = autor;
            this.Genero = genero;
            this.NumeroPaginas = numeroPaginas;
            this.Idioma = idioma;
        }

        public void Resumen()
        {
            Console.WriteLine($"📚 Autor: {Autor}");
            Console.WriteLine($"🌍 Idioma: {Idioma}");
        }
        public override string MostrarInformacion()
        {
            return base.MostrarInformacion() +
                $"\nAutor: {Autor}" +
                $"\nGénero: {Genero}" +
                $"\nNúmero de Páginas: {NumeroPaginas}" +
                $"\nIdioma: {Idioma}";

        }


    }
}
