using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TienditaApp
{
    internal class ItemCarrito
    {
        public Producto Producto {  get; set; }
        public int Cantidad { get; set; }

        public ItemCarrito(Producto producto, int cantidad) 
        { 
            this.Producto = producto;
            this.Cantidad = cantidad;
        }
        public float CalcularSubtotal()
        {
            float subtotal = Producto.Precio * Cantidad;
            return subtotal;
        }
    }
}
