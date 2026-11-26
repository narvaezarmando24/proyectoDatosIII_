using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoDatosIII_
{
        public class Registro
        {
            public int Id { get; set; }
            public int Canal { get; set; }
            public string Operacion { get; set; }
            public string Payload { get; set; }

            public Registro()
            {
                Operacion = string.Empty;
                Payload = string.Empty;
            }
            public override string ToString()
            {
                return "[ID: " + Id + ", Canal: " + Canal + ", Operacion: " + Operacion + ", Payload: " + Payload + "]";
            }
        }
}
