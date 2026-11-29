namespace ProyectoDatosIII_
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.txtVistaPrevia = new System.Windows.Forms.TextBox();
            this.btnCargarArchivo = new System.Windows.Forms.Button();
            this.btnContinuar = new System.Windows.Forms.Button();
            this.btnRoundRobin = new System.Windows.Forms.Button();
            this.btnDestroyer = new System.Windows.Forms.Button();
            this.btnStoryBuilder = new System.Windows.Forms.Button();
            this.btnCarrusel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Impact", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(46)))), ((int)(((byte)(147)))));
            this.lblTitulo.Location = new System.Drawing.Point(12, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(515, 27);
            this.lblTitulo.TabIndex = 7;
            this.lblTitulo.Text = "VI  //  SISTEMA LEONIDA — DECODIFICADOR DE TRANSMISIONES";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(14, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(434, 15);
            this.lblSubtitulo.TabIndex = 8;
            this.lblSubtitulo.Text = "Estructuras de Datos III — Pipeline de 6 Fases (Bicola, Pila, Cola) | Vice City Theme";
            // 
            // txtVistaPrevia
            // 
            this.txtVistaPrevia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVistaPrevia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(8)))), ((int)(((byte)(22)))));
            this.txtVistaPrevia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVistaPrevia.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVistaPrevia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(228)))), ((int)(((byte)(245)))));
            this.txtVistaPrevia.Location = new System.Drawing.Point(14, 62);
            this.txtVistaPrevia.Multiline = true;
            this.txtVistaPrevia.Name = "txtVistaPrevia";
            this.txtVistaPrevia.ReadOnly = true;
            this.txtVistaPrevia.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtVistaPrevia.Size = new System.Drawing.Size(680, 450);
            this.txtVistaPrevia.TabIndex = 1;
            // 
            // btnCargarArchivo
            // 
            this.btnCargarArchivo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCargarArchivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(46)))), ((int)(((byte)(147)))));
            this.btnCargarArchivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCargarArchivo.FlatAppearance.BorderSize = 0;
            this.btnCargarArchivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargarArchivo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCargarArchivo.ForeColor = System.Drawing.Color.White;
            this.btnCargarArchivo.Location = new System.Drawing.Point(708, 62);
            this.btnCargarArchivo.Name = "btnCargarArchivo";
            this.btnCargarArchivo.Size = new System.Drawing.Size(170, 36);
            this.btnCargarArchivo.TabIndex = 0;
            this.btnCargarArchivo.Text = "1. Cargar Archivo";
            this.btnCargarArchivo.UseVisualStyleBackColor = false;
            this.btnCargarArchivo.Click += new System.EventHandler(this.btnCargarArchivo_Click);
            // 
            // btnContinuar
            // 
            this.btnContinuar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnContinuar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(85)))), ((int)(((byte)(247)))));
            this.btnContinuar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnContinuar.Enabled = false;
            this.btnContinuar.FlatAppearance.BorderSize = 0;
            this.btnContinuar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContinuar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContinuar.ForeColor = System.Drawing.Color.White;
            this.btnContinuar.Location = new System.Drawing.Point(708, 108);
            this.btnContinuar.Name = "btnContinuar";
            this.btnContinuar.Size = new System.Drawing.Size(170, 36);
            this.btnContinuar.TabIndex = 2;
            this.btnContinuar.Text = "2. Distribuir Canales";
            this.btnContinuar.UseVisualStyleBackColor = false;
            this.btnContinuar.Click += new System.EventHandler(this.btnContinuar_Click);
            // 
            // btnRoundRobin
            // 
            this.btnRoundRobin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRoundRobin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(182)))), ((int)(((byte)(212)))));
            this.btnRoundRobin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRoundRobin.Enabled = false;
            this.btnRoundRobin.FlatAppearance.BorderSize = 0;
            this.btnRoundRobin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoundRobin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRoundRobin.ForeColor = System.Drawing.Color.White;
            this.btnRoundRobin.Location = new System.Drawing.Point(708, 154);
            this.btnRoundRobin.Name = "btnRoundRobin";
            this.btnRoundRobin.Size = new System.Drawing.Size(170, 36);
            this.btnRoundRobin.TabIndex = 3;
            this.btnRoundRobin.Text = "3. Round-Robin";
            this.btnRoundRobin.UseVisualStyleBackColor = false;
            this.btnRoundRobin.Click += new System.EventHandler(this.btnRoundRobin_Click);
            // 
            // btnDestroyer
            // 
            this.btnDestroyer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDestroyer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(63)))), ((int)(((byte)(94)))));
            this.btnDestroyer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDestroyer.Enabled = false;
            this.btnDestroyer.FlatAppearance.BorderSize = 0;
            this.btnDestroyer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDestroyer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDestroyer.ForeColor = System.Drawing.Color.White;
            this.btnDestroyer.Location = new System.Drawing.Point(708, 200);
            this.btnDestroyer.Name = "btnDestroyer";
            this.btnDestroyer.Size = new System.Drawing.Size(170, 36);
            this.btnDestroyer.TabIndex = 4;
            this.btnDestroyer.Text = "4. Destroyer";
            this.btnDestroyer.UseVisualStyleBackColor = false;
            this.btnDestroyer.Click += new System.EventHandler(this.btnDestroyer_Click);
            // 
            // btnStoryBuilder
            // 
            this.btnStoryBuilder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStoryBuilder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnStoryBuilder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStoryBuilder.Enabled = false;
            this.btnStoryBuilder.FlatAppearance.BorderSize = 0;
            this.btnStoryBuilder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStoryBuilder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStoryBuilder.ForeColor = System.Drawing.Color.White;
            this.btnStoryBuilder.Location = new System.Drawing.Point(708, 246);
            this.btnStoryBuilder.Name = "btnStoryBuilder";
            this.btnStoryBuilder.Size = new System.Drawing.Size(170, 36);
            this.btnStoryBuilder.TabIndex = 5;
            this.btnStoryBuilder.Text = "5. StoryBuilder";
            this.btnStoryBuilder.UseVisualStyleBackColor = false;
            this.btnStoryBuilder.Click += new System.EventHandler(this.btnStoryBuilder_Click);
            // 
            // btnCarrusel
            // 
            this.btnCarrusel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCarrusel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(146)))), ((int)(((byte)(60)))));
            this.btnCarrusel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCarrusel.Enabled = false;
            this.btnCarrusel.FlatAppearance.BorderSize = 0;
            this.btnCarrusel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCarrusel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCarrusel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(14)))), ((int)(((byte)(38)))));
            this.btnCarrusel.Location = new System.Drawing.Point(708, 292);
            this.btnCarrusel.Name = "btnCarrusel";
            this.btnCarrusel.Size = new System.Drawing.Size(170, 36);
            this.btnCarrusel.TabIndex = 6;
            this.btnCarrusel.Text = "6. Ver Carrusel";
            this.btnCarrusel.UseVisualStyleBackColor = false;
            this.btnCarrusel.Click += new System.EventHandler(this.btnCarrusel_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(14)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(894, 526);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnCarrusel);
            this.Controls.Add(this.btnStoryBuilder);
            this.Controls.Add(this.btnDestroyer);
            this.Controls.Add(this.btnRoundRobin);
            this.Controls.Add(this.btnContinuar);
            this.Controls.Add(this.txtVistaPrevia);
            this.Controls.Add(this.btnCargarArchivo);
            this.MinimumSize = new System.Drawing.Size(894, 526);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Archivos Leonida — Decodificador de Transmisiones";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnCargarArchivo;
        private System.Windows.Forms.TextBox txtVistaPrevia;
        private System.Windows.Forms.Button btnContinuar;
        private System.Windows.Forms.Button btnRoundRobin;
        private System.Windows.Forms.Button btnDestroyer;
        private System.Windows.Forms.Button btnStoryBuilder;
        private System.Windows.Forms.Button btnCarrusel;
    }
}
