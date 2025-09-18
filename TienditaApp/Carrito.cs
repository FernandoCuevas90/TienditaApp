using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TienditaApp
{
    internal class Carrito
    {
         List<ItemCarrito> Productos = new List<ItemCarrito>();


        public void AgregarProducto(ItemCarrito itemCarrito)
        {
            Productos.Add(itemCarrito);
        }

        public void MostrarProductos()
        {
            if (Productos.Count == 0)
            {
                Console.WriteLine("No hay productos en la lista");
                return; //evita que se ejecute el foreach si no hay productos
            }

            foreach (var Producto in Productos)
            {
                Console.WriteLine($"{Producto.Producto.MostrarInformacion()}\nCantidad: {Producto.Cantidad}\nSubtotal: ${Producto.CalcularSubtotal()}");
            }
        }

        public float CalcularTotal()
        {
            float acu = 0;

            foreach (var Producto in Productos)
            {
                acu += Producto.CalcularSubtotal();
            }
            return acu;
        }
    }
}
