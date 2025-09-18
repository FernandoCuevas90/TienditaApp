using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TienditaApp
{
    internal class Electronico : Producto
    {
        public int garantia { get; set; }

        public Electronico(string nombre, float precio, int stock, int id, int garantia)
            : base(nombre, precio, stock, id)
        {
            this.garantia = garantia;
        }

        public void VerificarGarantia()
        {
            string estado = (garantia < 12) ? "La garantía esta vigente" : "La garantía ha expirado";
            if (garantia >= 12)
            {
                Console.WriteLine("¿Desea extender su garantía por otro año? (S/N)");
                string respuesta = Console.ReadLine().ToLower();

                if(respuesta == "s")
                {
                    ExtenderGarantia();
                }
                else
                {
                    Console.WriteLine("La garantía no ha sido extendida");
                }
            }
        }

        public void ExtenderGarantia()
        {
            garantia += 12; //suma 12 meses a la garantía actual 
            Console.WriteLine($"La garantía ha sido extendida. Ahora es de {garantia} meses");
        }

       public override string MostrarInformacion()
        {
            return base.MostrarInformacion() + $"\nGarantía: {garantia}";
        }

    }
}

