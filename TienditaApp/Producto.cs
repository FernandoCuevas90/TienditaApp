using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TienditaApp
{
    internal class Producto
    {
        public string Nombre { get; set; }
        public float Precio { get; set; }
        public int Stock { get; set; }
        public int Id { get; set; }

        public Producto(string nombre, float precio, int stock, int id)
        {
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
            Id = id;
        }


        public float CalcularTotal(int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor que cero");
            }
            if (cantidad > Stock)
            {
                throw new ArgumentException("La cantidad solicitada excede el stock disponible");
            }

            float Total = this.Precio * cantidad;

            return Total;
        }

        public virtual string MostrarInformacion()
        {
            return $"ID: {Id}\nNombre: {Nombre}\nPrecio: ${Precio}\nStock: {Stock}";
        }

        public override string ToString()
        {
            return MostrarInformacion();

        }
    }
}

