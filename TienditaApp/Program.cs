using System;
using System.Collections.Generic;

namespace TienditaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carrito carrito = new Carrito();

            // Lista de productos disponibles
            List<Producto> productos = new List<Producto>
            {
                new Ropa("Camisa", 250, 10, 1, "M", "Algodón"),
                new Libro("El Principito", 150, 5, 2, "Antoine de Saint-Exupéry", "Fábula", 96, "Español"),
                new Electronico("Audífonos", 800, 3, 3, 24),
                new Cosmetico("Labial", 120, 8, 4, "Maybelline", DateTime.Now.AddMonths(8), true),
                new Juguete("Pelota", 100, 15, 5, 6, "Caucho")
            };

            int opcion;

            do
            {
                Console.WriteLine("\n===== MENÚ TIENDITA =====");
                Console.WriteLine("1. Ver productos disponibles");
                Console.WriteLine("2. Agregar producto al carrito");
                Console.WriteLine("3. Ver productos en el carrito");
                Console.WriteLine("4. Calcular total de la compra");
                Console.WriteLine("5. Recomendación de lavado (ropa)");
                Console.WriteLine("6. Verificar garantía (electrónicos)");
                Console.WriteLine("7. Revisar expiración (cosméticos)");
                Console.WriteLine("8. Salir");
                Console.Write("Elige una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("❌ Entrada no válida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("\n--- Productos disponibles ---");
                        foreach (var p in productos)
                        {
                            Console.WriteLine(p.MostrarInformacion());
                            Console.WriteLine("----------------------------");
                        }
                        break;

                    case 2:
                        Console.Write("Ingresa el ID del producto que deseas agregar: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            var prod = productos.Find(p => p.Id == id);
                            if (prod != null)
                            {
                                Console.Write("Cantidad: ");
                                if (int.TryParse(Console.ReadLine(), out int cantidad))
                                {
                                    try
                                    {
                                        carrito.AgregarProducto(new ItemCarrito(prod, cantidad));
                                        Console.WriteLine("✅ Producto agregado al carrito.");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"⚠️ {ex.Message}");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("❌ Producto no encontrado.");
                            }
                        }
                        break;

                    case 3:
                        Console.WriteLine("\n--- Carrito ---");
                        carrito.MostrarProductos();
                        break;

                    case 4:
                        Console.WriteLine($"\n💰 Total a pagar: ${carrito.CalcularTotal()}");
                        break;

                    case 5:
                        Console.Write("Ingresa el ID de la prenda: ");
                        if (int.TryParse(Console.ReadLine(), out int idRopa))
                        {
                            var prenda = productos.Find(p => p.Id == idRopa && p is Ropa) as Ropa;
                            if (prenda != null)
                            {
                                prenda.RecomendacionLavado();
                            }
                            else
                            {
                                Console.WriteLine("❌ No es un producto de tipo ropa o no existe.");
                            }
                        }
                        break;

                    case 6:
                        Console.Write("Ingresa el ID del electrónico: ");
                        if (int.TryParse(Console.ReadLine(), out int idElec))
                        {
                            var elec = productos.Find(p => p.Id == idElec && p is Electronico) as Electronico;
                            if (elec != null)
                            {
                                elec.VerificarGarantia();
                            }
                            else
                            {
                                Console.WriteLine("❌ No es un producto electrónico o no existe.");
                            }
                        }
                        break;

                    case 7:
                        Console.Write("Ingresa el ID del cosmético: ");
                        if (int.TryParse(Console.ReadLine(), out int idCos))
                        {
                            var cos = productos.Find(p => p.Id == idCos && p is Cosmetico) as Cosmetico;
                            if (cos != null)
                            {
                                cos.VerificarExpiracion();
                            }
                            else
                            {
                                Console.WriteLine("❌ No es un cosmético o no existe.");
                            }
                        }
                        break;

                    case 8:
                        Console.WriteLine("👋 Gracias por usar TienditaApp. ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("❌ Opción no válida.");
                        break;
                }

            } while (opcion != 8);
        }
    }
}
