using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoDatosIII_
{
    public partial class Form1 : Form
    {
        // =====================================================================
        // VARIABLES GLOBALES — compartidas por todas las fases
        // =====================================================================
        private string contenidoTransmisiones = string.Empty;
        private string contenidoFase2 = string.Empty;

        // Fase 2: canales de distribución
        private colaConBicola<Registro> canal1 = new colaConBicola<Registro>();
        private colaConBicola<Registro> canal2 = new colaConBicola<Registro>();
        private colaConBicola<Registro> canal3 = new colaConBicola<Registro>();

        // Fase 3 → Fase 4/5: colas de salida del Round-Robin
        private colaConBicola<Registro> colaGuardado = new colaConBicola<Registro>();
        private colaConBicola<Registro> colaEliminados = new colaConBicola<Registro>();

        // Fase 5 → Fase 6: estructura final con páginas y audio
        private bicola<Pagina> bicolaPaginas = new bicola<Pagina>();
        private string audioBase64 = string.Empty;

        public Form1()
        {
            InitializeComponent();
            btnContinuar.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // =====================================================================
        // FASE 1 — FILE READER: carga y muestra el archivo transmisiones.txt
        // =====================================================================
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
                    btnRoundRobin.Enabled = false;
                    btnDestroyer.Enabled = false;
                    btnStoryBuilder.Enabled = false;
                    btnCarrusel.Enabled = false;
                    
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

        // =====================================================================
        // FASE 2 — CHANNEL ENQUEVER: parsea líneas y distribuye en canal1/2/3
        // =====================================================================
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
            btnRoundRobin.Enabled = !canal1.estaVacia() || !canal2.estaVacia() || !canal3.estaVacia();
        }

        
        // =====================================================================
        // FASE 3 — ROUND-ROBIN SIMULATOR: procesa registros de los 3 canales
        // =====================================================================
        private void btnRoundRobin_Click(object sender, EventArgs e)
        {
            RoundRobinSimulator();
            // Como los 3 canales quedan vacíos tras el Round-Robin, desactivamos este botón
            btnRoundRobin.Enabled = false;
        }

        private void RoundRobinSimulator()
        {
            // Reiniciamos las colas de salida por si se vuelve a correr desde cero
            colaGuardado = new colaConBicola<Registro>();
            colaEliminados = new colaConBicola<Registro>();

            int inversiones = 0;

            // Mientras quede al menos 1 registro en cualquiera de los 3 canales
            while (!canal1.estaVacia() || !canal2.estaVacia() || !canal3.estaVacia())
            {
                // Turno estricto: 1 registro de canal1, luego 1 de canal2, luego 1 de canal3
                if (!canal1.estaVacia())
                {
                    Registro reg = canal1.Desencolar();
                    if (ProcesarRegistroRoundRobin(reg))
                        inversiones++;
                }

                if (!canal2.estaVacia())
                {
                    Registro reg = canal2.Desencolar();
                    if (ProcesarRegistroRoundRobin(reg))
                        inversiones++;
                }

                if (!canal3.estaVacia())
                {
                    Registro reg = canal3.Desencolar();
                    if (ProcesarRegistroRoundRobin(reg))
                        inversiones++;
                }
            }

            // Mostramos en pantalla sin destruir los datos (reutilizando su método existente)
            StringBuilder reporte = new StringBuilder();
            reporte.AppendLine("=== RESULTADO FASE 3: ROUND-ROBIN ===");
            reporte.AppendLine("Canales restantes -> C1: " + canal1.Cantidad + " | C2: " + canal2.Cantidad + " | C3: " + canal3.Cantidad);
            reporte.AppendLine("Inversiones ejecutadas (INVERTIR): " + inversiones);
            reporte.AppendLine();

            reporte.AppendLine("=== COLA GUARDADO (" + colaGuardado.Cantidad + " registros) ===");
            reporte.AppendLine(FormatearColaSinPerderDatos(colaGuardado));
            reporte.AppendLine();

            reporte.AppendLine("=== COLA ELIMINADOS (" + colaEliminados.Cantidad + " registros) ===");
            reporte.AppendLine(FormatearColaSinPerderDatos(colaEliminados));

            txtVistaPrevia.SuspendLayout();
            txtVistaPrevia.Text = reporte.ToString();
            txtVistaPrevia.SelectionStart = 0;
            txtVistaPrevia.ScrollToCaret();
            txtVistaPrevia.ResumeLayout();
            btnDestroyer.Enabled = !colaEliminados.estaVacia();
        }

        // Devuelve true si la operación fue INVERTIR (solo para contarlo en el reporte)
        private bool ProcesarRegistroRoundRobin(Registro reg)
        {
            if (reg == null)
                return false;

            if (reg.Operacion == "AUDIO" || reg.Operacion == "IMAGEN" || reg.Operacion == "TEXTO")
            {
                colaGuardado.Encolar(reg);
            }
            else if (reg.Operacion == "DESTRUIR")
            {
                colaEliminados.Encolar(reg);
            }
            else if (reg.Operacion == "INVERTIR")
            {
                InvertirColaGuardado();
                return true;
            }

            return false;
        }

        // Usa una pila auxiliar para voltear el orden actual de colaGuardado
        private void InvertirColaGuardado()
        {
            pilaConBicola<Registro> pilaAux = new pilaConBicola<Registro>();

            // Vaciamos la cola dentro de la pila (el primero pasa al fondo, el último al tope)
            while (!colaGuardado.estaVacia())
            {
                pilaAux.apilar(colaGuardado.Desencolar());
            }

            // Regresamos todo de la pila a la cola (ahora salen en orden inverso)
            while (!pilaAux.estaVacia())
            {
                colaGuardado.Encolar(pilaAux.desapilar());
            }
            }

        // =====================================================================
        // FASE 4 — DESTROYER: elimina definitivamente los registros señuelo
        // =====================================================================
        private void btnDestroyer_Click(object sender, EventArgs e)
        {
            if (colaEliminados.estaVacia())
            {
                MessageBox.Show("No hay registros en colaEliminados.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnDestroyer.Enabled = false;
                return;
            }

            // 1. Mostramos primero en pantalla exactamente lo que se va a eliminar
            StringBuilder vistaEliminados = new StringBuilder();
            vistaEliminados.AppendLine("=== REGISTROS PENDIENTES DE DESTRUCCIÓN (" + colaEliminados.Cantidad + ") ===");
            vistaEliminados.AppendLine(FormatearColaSinPerderDatos(colaEliminados));

            txtVistaPrevia.SuspendLayout();
            txtVistaPrevia.Text = vistaEliminados.ToString();
            txtVistaPrevia.SelectionStart = 0;
            txtVistaPrevia.ScrollToCaret();
            txtVistaPrevia.ResumeLayout();

            // 2. Confirmación obligatoria antes de vaciar la cola
            DialogResult confirmacion = MessageBox.Show(
                "Se eliminarán definitivamente " + colaEliminados.Cantidad + " registros señuelo (DESTRUIR).\n\n¿Deseas continuar?",
                "Confirmar Fase 4: Destroyer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmacion != DialogResult.Yes)
            {
                MessageBox.Show("Destrucción cancelada. La cola de eliminados sigue intacta.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 3. Ejecutamos la destrucción y mostramos el reporte devuelto
            string reporteDestruccion = Destroyer(colaEliminados);

            txtVistaPrevia.SuspendLayout();
            txtVistaPrevia.Text = reporteDestruccion;
            txtVistaPrevia.SelectionStart = 0;
            txtVistaPrevia.ScrollToCaret();
            txtVistaPrevia.ResumeLayout();
            btnDestroyer.Enabled = false;
            btnStoryBuilder.Enabled = !colaGuardado.estaVacia();
        }

        // =====================================================================
        // FASE 5 — STORY BUILDER: construye Bicola<Pagina> con imagen+texto+audio
        // =====================================================================
        private void btnStoryBuilder_Click(object sender, EventArgs e)
        {
            if (colaGuardado.estaVacia())
            {
                MessageBox.Show("No hay registros en colaGuardado para armar la historia.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StoryBuilder();
            btnStoryBuilder.Enabled = false;
            btnCarrusel.Enabled = !bicolaPaginas.estaVacia();
        }

        private void StoryBuilder()
        {
            bicolaPaginas = new bicola<Pagina>();
            audioBase64 = string.Empty;

            Image imagenActual = null;
            int numeroPagina = 1;

            while (!colaGuardado.estaVacia())
            {
                Registro reg = colaGuardado.Desencolar();
                if (reg == null)
                    continue;

                if (reg.Operacion == "AUDIO")
                {
                    audioBase64 = reg.Payload ?? string.Empty;
                }
                else if (reg.Operacion == "IMAGEN")
                {
                    imagenActual = DecodificarImagenBase64(reg.Payload);
                }
                else if (reg.Operacion == "TEXTO")
                {
                    string textoDescifrado = InvertirTextoConPila(reg.Payload);
                    Pagina pagina = new Pagina(numeroPagina, imagenActual, textoDescifrado);
                    bicolaPaginas.insertarAlFinal(pagina);
                    numeroPagina++;
                }
            }

            StringBuilder reporte = new StringBuilder();
            reporte.AppendLine("=== RESULTADO FASE 5: STORY BUILDER ===");
            reporte.AppendLine("Páginas construidas en Bicola<Pagina>: " + bicolaPaginas.Cantidad);
            reporte.AppendLine("Audio Base64 cargado: " + (string.IsNullOrEmpty(audioBase64) ? "No" : "Sí (" + audioBase64.Length + " caracteres)"));
            reporte.AppendLine("Registros restantes en colaGuardado: " + colaGuardado.Cantidad);
            reporte.AppendLine();

            foreach (Pagina p in bicolaPaginas)
            {
                string estadoImg = p.Imagen != null ? (p.Imagen.Width + "x" + p.Imagen.Height + "px") : "Sin imagen";
                reporte.AppendLine("  Página #" + p.Numero + " [" + estadoImg + "] -> " + p.Descripcion);
            }

            txtVistaPrevia.SuspendLayout();
            txtVistaPrevia.Text = reporte.ToString();
            txtVistaPrevia.SelectionStart = 0;
            txtVistaPrevia.ScrollToCaret();
            txtVistaPrevia.ResumeLayout();
        }

        private string InvertirTextoConPila(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            pilaConBicola<char> pila = new pilaConBicola<char>();
            for (int i = 0; i < texto.Length; i++)
            {
                pila.apilar(texto[i]);
            }

            StringBuilder sb = new StringBuilder(texto.Length);
            while (!pila.estaVacia())
            {
                sb.Append(pila.desapilar());
            }

            return sb.ToString();
        }

        private Image DecodificarImagenBase64(string base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
                return null;

            byte[] bytes = Convert.FromBase64String(base64.Trim());
            using (MemoryStream ms = new MemoryStream(bytes))
            using (Image imgTemp = Image.FromStream(ms))
            {
                return new Bitmap(imgTemp);
            }
        }

        private string Destroyer(colaConBicola<Registro> cola)
        {
            StringBuilder reporte = new StringBuilder();
            reporte.AppendLine("=== RESULTADO FASE 4: DESTROYER ===");

            int eliminados = 0;

            while (!cola.estaVacia())
            {
                Registro reg = cola.Desencolar();
                eliminados++;

                string payload = reg.Payload ?? string.Empty;
                string preview = payload.Length > 60
                    ? payload.Substring(0, 60) + "... [total: " + payload.Length + " caracteres]"
                    : payload;

                reporte.AppendLine("  [ELIMINADO #" + eliminados + "] ID: " + reg.Id + " | Canal: " + reg.Canal + " | Op: " + reg.Operacion + " | Payload: " + preview);
            }

            reporte.AppendLine();
            reporte.AppendLine("Total de registros destruidos: " + eliminados);
            reporte.AppendLine("Registros restantes en colaEliminados: " + cola.Cantidad);

            return reporte.ToString();
        }



        // =====================================================================
        // FASE 6 — CARRUSEL: abre FormCarrusel con navegación circular y audio
        // =====================================================================
        private void btnCarrusel_Click(object sender, EventArgs e)
        {
            if (bicolaPaginas == null || bicolaPaginas.estaVacia())
            {
                MessageBox.Show("No hay páginas construidas para mostrar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (FormCarrusel carrusel = new FormCarrusel(bicolaPaginas, audioBase64))
            {
                carrusel.ShowDialog(this);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            AudioPlayer.Detener();
            if (bicolaPaginas != null)
            {
                foreach (Pagina p in bicolaPaginas)
                {
                    if (p != null && p.Imagen != null)
                        p.Imagen.Dispose();
                }
            }
            base.OnFormClosing(e);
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
