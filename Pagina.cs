using System.Drawing;

namespace ProyectoDatosIII_
{
    // =====================================================================
    // TDA PAGINA — modelo de datos construido en la Fase 5 (StoryBuilder)
    // Usado en: Fase 5 (construcción) y Fase 6 (visualización en carrusel)
    // =====================================================================
    public class Pagina
    {
        public int Numero { get; set; }
        public Image Imagen { get; set; }
        public string Descripcion { get; set; }

        public Pagina(int numero, Image imagen, string descripcion)
        {
            Numero = numero;
            Imagen = imagen;
            Descripcion = descripcion ?? string.Empty;
        }

        public override string ToString()
        {
            return "Página " + Numero + ": " + Descripcion;
        }
    }
}
