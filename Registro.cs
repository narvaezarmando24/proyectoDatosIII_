using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoDatosIII_
{
    // =====================================================================
    // TDA REGISTRO — modelo de datos leído del archivo transmisiones.txt
    // Usado en: Fase 1 (lectura), Fase 2 (parseo), Fase 3 (Round-Robin),
    //           Fase 4 (Destroyer), Fase 5 (StoryBuilder)
    // =====================================================================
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
