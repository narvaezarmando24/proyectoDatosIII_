using System;
using System.Windows.Forms;

namespace ProyectoDatosIII_
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// Abre primero la Portada de Créditos y luego el Form1.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (FormCreditos portada = new FormCreditos())
            {
                if (portada.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new Form1());
                }
            }
        }
    }
}
