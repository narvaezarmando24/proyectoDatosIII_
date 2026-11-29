using System;
using System.Windows.Forms;

namespace ProyectoDatosIII_
{
    // =====================================================================
    // PORTADA / CRÉDITOS — Splash Screen con temática GTA VI (Vice City)
    // Autores: Maximiliano Fernández (31.062.092) y Armando Narváez (31.298.494)
    // =====================================================================
    public partial class FormCreditos : Form
    {
        public FormCreditos()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
