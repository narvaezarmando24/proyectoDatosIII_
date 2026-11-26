using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ProyectoDatosIII_
{
    public partial class Form1 : Form
    {
        private string contenidoTransmisiones = string.Empty;
        private string contenidoFase2 = string.Empty;

        private colaConBicola<Registro> canal1 = new colaConBicola<Registro>();
        private colaConBicola<Registro> canal2 = new colaConBicola<Registro>();
        private colaConBicola<Registro> canal3 = new colaConBicola<Registro>();

        public Form1()
        {
            InitializeComponent();
            btnContinuar.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnCargarArchivo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogo = new OpenFileDialog())
            {
                dialogo.Title = "Seleccionar transmisiones.txt";
                dialogo.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";

                if (dialogo.ShowDialog() == DialogResult.OK)
                {
                    contenidoTransmisiones = FileReader(dialogo.FileName);
                    btnContinuar.Enabled = !string.IsNullOrEmpty(contenidoTransmisiones);
                }
            }
        }

        public string FileReader(string ruta)
        {
            try
            {
                if (!File.Exists(ruta))
                {
                    MessageBox.Show("No se encontró el archivo indicado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return string.Empty;
                }

                StringBuilder vistaPrevia = new StringBuilder();
                StringBuilder contenidoCompleto = new StringBuilder();

                using (StreamReader lector = new StreamReader(ruta, Encoding.UTF8))
                {
                    string linea;
                    int indiceLinea = 0;

                    while ((linea = lector.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(linea))
                            continue;

                        indiceLinea++;
                        string lineaLimpia = linea.Trim();
                        contenidoCompleto.AppendLine(lineaLimpia);

                        int largoRecorte = Math.Min(lineaLimpia.Length, 50);
                        string fragmento = lineaLimpia.Substring(0, largoRecorte);

                        vistaPrevia.AppendLine("Línea " + indiceLinea + ": " + fragmento + "... (Longitud: " + lineaLimpia.Length + ")");
                    }
                }

                txtVistaPrevia.SuspendLayout();
                txtVistaPrevia.Text = vistaPrevia.ToString();
                txtVistaPrevia.SelectionStart = 0;
                txtVistaPrevia.ScrollToCaret();
                txtVistaPrevia.ResumeLayout();

                return contenidoCompleto.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private void btnContinuar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(contenidoTransmisiones))
            {
                MessageBox.Show("Primero carga el archivo .txt", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            contenidoFase2 = contenidoTransmisiones;
            channelEnquever(contenidoFase2);
        }

        private void channelEnquever(string contenido)
        {
            canal1 = new colaConBicola<Registro>();
            canal2 = new colaConBicola<Registro>();
            canal3 = new colaConBicola<Registro>();

            if (string.IsNullOrWhiteSpace(contenido))
            {
                txtVistaPrevia.Clear();
                return;
            }

            string[] lineas = contenido.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder reporte = new StringBuilder();

            for (int i = 0; i < lineas.Length; i++)
            {
                string lineaLimpia = lineas[i].Trim();
                if (string.IsNullOrEmpty(lineaLimpia))
                    continue;

                Registro reg = extraerRegistroConPila(lineaLimpia);
                if (reg.Canal == 1)
                {
                    canal1.Encolar(reg);
                }
                else if (reg.Canal == 2)
                {
                    canal2.Encolar(reg);
                }
                else if (reg.Canal == 3)
                {
                    canal3.Encolar(reg);
                }
                else
                {
                    int largoRecorte = Math.Min(lineaLimpia.Length, 60);
                    string fragmento = lineaLimpia.Substring(0, largoRecorte);
                    reporte.AppendLine("Línea " + (i + 1) + ": Canal desconocido (" + reg.Canal + "): " + fragmento + "... (Longitud: " + lineaLimpia.Length + ")");
                }
            }

            reporte.AppendLine("=== CANAL 1 ===");
            reporte.AppendLine(FormatearColaSinPerderDatos(canal1));
            reporte.AppendLine();

            reporte.AppendLine("=== CANAL 2 ===");
            reporte.AppendLine(FormatearColaSinPerderDatos(canal2));
            reporte.AppendLine();

            reporte.AppendLine("=== CANAL 3 ===");
            reporte.AppendLine(FormatearColaSinPerderDatos(canal3));

            txtVistaPrevia.SuspendLayout();
            txtVistaPrevia.Text = reporte.ToString();
            txtVistaPrevia.SelectionStart = 0;
            txtVistaPrevia.ScrollToCaret();
            txtVistaPrevia.ResumeLayout();
        }

        private string FormatearColaSinPerderDatos(colaConBicola<Registro> cola)
        {
            if (cola == null || cola.estaVacia())
                return "[Cola vacía]";

            const int maxPayloadPreview = 60;
            StringBuilder sb = new StringBuilder();
            int contador = 0;

            cola.recorrer(reg =>
            {
                if (reg == null)
                    return;

                contador++;
                string payload = reg.Payload ?? string.Empty;
                string payloadPreview = payload.Length > maxPayloadPreview
                    ? payload.Substring(0, maxPayloadPreview) + "... [total: " + payload.Length + " caracteres]"
                    : payload;

                sb.AppendLine(
                    "  " + contador + ". [ID: " + reg.Id +
                    ", Canal: " + reg.Canal +
                    ", Operacion: " + reg.Operacion +
                    ", Payload: " + payloadPreview + "]"
                );
            });

            return sb.ToString().TrimEnd();
        }

        private Registro extraerRegistroConPila(string linea)
        {
            pilaConBicola<char> pilaDeLimitadores = new pilaConBicola<char>();
            StringBuilder acumulador = new StringBuilder();
            Registro registro = new Registro();
            char delimitadorActivo = '\0';

            for (int i = 0; i < linea.Length; i++)
            {
                char c = linea[i];
                if (EsApertura(c))
                {
                    pilaDeLimitadores.apilar(c);
                    delimitadorActivo = c;
                    acumulador.Clear();
                }
                else if (delimitadorActivo != '\0' && EsCierreCorrespondiente(delimitadorActivo, c))
                {
                    string contenidoCampo = acumulador.ToString();
                    AsignarCampoRegistro(registro, delimitadorActivo, contenidoCampo);

                    acumulador.Clear();
                    pilaDeLimitadores.desapilar();
                    delimitadorActivo = pilaDeLimitadores.estaVacia() ? '\0' : pilaDeLimitadores.tope();
                }
                else if (delimitadorActivo != '\0')
                {
                    acumulador.Append(c);
                }
            }

            return registro;
        }

        private bool EsApertura(char c)
        {
            return c == '(' || c == '[' || c == '<' || c == '{';
        }

        private bool EsCierreCorrespondiente(char apertura, char cierre)
        {
            return (apertura == '(' && cierre == ')') ||
                   (apertura == '[' && cierre == ']') ||
                   (apertura == '<' && cierre == '>') ||
                   (apertura == '{' && cierre == '}');
        }

        private void AsignarCampoRegistro(Registro registro, char apertura, string valor)
        {
            if (apertura == '(')
            {
                int id;
                if (int.TryParse(valor, out id))
                    registro.Id = id;
            }
            else if (apertura == '[')
            {
                int canal;
                if (int.TryParse(valor, out canal))
                    registro.Canal = canal;
            }
            else if (apertura == '<')
            {
                registro.Operacion = valor.Trim().ToUpperInvariant();
            }
            else if (apertura == '{')
            {
                registro.Payload = valor;
            }
        }
    }
}
