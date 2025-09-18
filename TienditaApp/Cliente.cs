using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TienditaApp
{
    internal class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }

        public Cliente (int id, string nombre, string correoElectronico, string telefono)
        {
          this.Id = id;
          this.Nombre = nombre;   
          this.CorreoElectronico = correoElectronico;
          this.Telefono = telefono;  
        }

        public string DatosCliente()
        {
            return $"Cliente:\nId: {Id}\nNombre: {Nombre}\nCorreoElectrónico: {CorreoElectronico}\nTeléfono: {Telefono}"; 
                    
            
        }


    }
}
