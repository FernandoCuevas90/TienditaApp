using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TienditaApp
{
    internal class Cosmetico : Producto
    {
        public string Marca { get; set; }
        public DateTime FechaExpiracion { get; set; }
        public bool EsVegano { get; set; }

        public Cosmetico(string nombre, float precio, int stock, int id,
            string marca, DateTime fechaExpiracion, bool esVegano) : base(nombre, precio, stock, id)
        {
            this.Marca = marca;
            this.FechaExpiracion = fechaExpiracion;
            this.EsVegano = esVegano;
        }

        public void VerificarExpiracion()
        {
            int mesesRestantes = ((FechaExpiracion.Year - DateTime.Today.Year) * 12) + FechaExpiracion.Month - DateTime.Today.Month;

            if (FechaExpiracion < DateTime.Today)
            {
                Console.WriteLine("El producto ya expiró");
            }
            else if (mesesRestantes <= 6)
            {
                Console.WriteLine($"⚠️ El producto está próximo a vencer en {mesesRestantes} meses");

            }
            else
            {
                Console.WriteLine("Producto en buen estado!! ");
            }
        }

        public override string MostrarInformacion()
        {
            return base.MostrarInformacion() + $"\nMarca: {Marca}\nEs Vegano: {(EsVegano ? "Sí" : "No")}\nFecha de Expiración: {FechaExpiracion.ToShortDateString()}"; ;
        }
    }
}
