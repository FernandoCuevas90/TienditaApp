using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace TienditaApp
{
    internal class Ropa : Producto
    {
        public string Talla {  get; set; }
        public string Material { get; set; }

        public Ropa(string nombre, float precio, int stock, int id, string talla, string material)
            : base (nombre, precio, stock, id)
        {
            this.Talla = talla;
            this.Material = material;
        }

        public string RecomendacionLavado()
        {
            int opcion = 0;
            string mensaje = "";

            do
            { 
            Console.WriteLine("Elige una opción del material de tu prenda para saber como lavarlo: ");
            Console.WriteLine("1. Algodón");
            Console.WriteLine("2. Seda");
            Console.WriteLine("3. Poliéster");
            Console.WriteLine("4. Otra opción");
            Console.WriteLine("5. Salir");
            Console.WriteLine("Elige una opción");
            
            if(!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Entrada no válida. Intenta de nuevo.\n");
                continue;
            }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Algodón: Lavar con agua fría");
                        break;
                    case 2:
                        Console.WriteLine("Seda: Lavar en seco");
                        break;
                    case 3:
                        Console.WriteLine("Poliéster: Lavar con agua tibia");
                        break;
                    case 4:
                        Console.WriteLine("Siga las instrucciones de lavado de la etiqueta");
                        break;
                    case 5:
                        Console.WriteLine("Gracias por su visita. ¡Hasta pronto!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }
            }
            while (opcion < 1 || opcion > 5);

            return mensaje;
            
        }


        public override string MostrarInformacion()
        {
            return base.MostrarInformacion() + $"\nTalla: {Talla}\nMaterial: {Material}";
        }
    }
}

