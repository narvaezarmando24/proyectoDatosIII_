using System;
using System.Windows.Forms;

namespace ProyectoDatosIII_
{
    // =====================================================================
    // FORMULARIO CARRUSEL — FASE 6
    // Muestra las páginas (Bicola<Pagina>) con navegación circular.
    // Al abrirse reproduce el audio; al cerrarse lo detiene.
    // Teclas: ← Retroceder   → Avanzar
    // =====================================================================
    public partial class FormCarrusel : Form
    {
        private readonly bicola<Pagina> bicolaPaginas;
        private readonly string audioBase64;

        public FormCarrusel()
        {
            InitializeComponent();
        }

        public FormCarrusel(bicola<Pagina> paginas, string audioBase64) : this()
        {
            this.bicolaPaginas = paginas;
            this.audioBase64 = audioBase64 ?? string.Empty;
        }

        private void FormCarrusel_Load(object sender, EventArgs e)
        {
            AudioPlayer.ReproducirBase64(audioBase64);
            MostrarPaginaActual();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            Retroceder();
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            Avanzar();
        }

        private void FormCarrusel_FormClosing(object sender, FormClosingEventArgs e)
        {
            AudioPlayer.Detener();
            pbImagen.Image = null;
        }

        private void MostrarPaginaActual()
        {
            if (bicolaPaginas == null || bicolaPaginas.estaVacia())
            {
                lblPagina.Text = "Sin páginas para mostrar";
                pbImagen.Image = null;
                txtDescripcion.Text = string.Empty;
                return;
            }

            Pagina actual = bicolaPaginas.verFrente();
            lblPagina.Text = "Página #" + actual.Numero + "  (Total en carrusel: " + bicolaPaginas.Cantidad + ")";
            pbImagen.Image = actual.Imagen;
            txtDescripcion.Text = actual.Descripcion;
        }

        private void Avanzar()
        {
            if (bicolaPaginas == null || bicolaPaginas.estaVacia())
                return;

            Pagina frente = bicolaPaginas.eliminarDelFrente();
            bicolaPaginas.insertarAlFinal(frente);
            MostrarPaginaActual();
        }

        private void Retroceder()
        {
            if (bicolaPaginas == null || bicolaPaginas.estaVacia())
                return;

            Pagina final = bicolaPaginas.eliminarDelFinal();
            bicolaPaginas.insertarAlFrente(final);
            MostrarPaginaActual();
        }

        // Captura las flechas izquierda y derecha del teclado siempre
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Right)
            {
                Avanzar();
                return true;
            }
            if (keyData == Keys.Left)
            {
                Retroceder();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
