using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TienditaApp
{
    internal class Juguete : Producto
    {
        public int EdadRecomendada { get; set; }
        public string Material { get; set; }

        public Juguete(string nombre, float precio, int stock, int id, int edadRecomendad, string material)
            : base(nombre, precio, stock, id)
        {
            this.EdadRecomendada = edadRecomendad;
            this.Material = material;
        }

        public void EsSeguroPara(int edad)
        {
            if (edad > EdadRecomendada)
            {
                Console.WriteLine("✅ Es seguro para esta edad.");

            }
            else
            {
                Console.WriteLine("⚠️ No es recomendable para esta edad.");

            }
        }

        public override string MostrarInformacion()
        {
            return base.MostrarInformacion() + $"\nEdad Recomendada: {EdadRecomendada}\nMaterial: {Material}";
        }
    }
}


