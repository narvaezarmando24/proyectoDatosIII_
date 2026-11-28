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
            this.btnCargarArchivo = new System.Windows.Forms.Button();
            this.txtVistaPrevia = new System.Windows.Forms.TextBox();
            this.btnContinuar = new System.Windows.Forms.Button();
            this.btnRoundRobin = new System.Windows.Forms.Button();
            this.btnDestroyer = new System.Windows.Forms.Button();
            this.btnStoryBuilder = new System.Windows.Forms.Button();
            this.btnCarrusel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCargarArchivo
            // 
            this.btnCargarArchivo.Location = new System.Drawing.Point(700, 36);
            this.btnCargarArchivo.Name = "btnCargarArchivo";
            this.btnCargarArchivo.Size = new System.Drawing.Size(75, 23);
            this.btnCargarArchivo.TabIndex = 0;
            this.btnCargarArchivo.Text = "Cargar transmisiones.txt";
            this.btnCargarArchivo.UseVisualStyleBackColor = true;
            this.btnCargarArchivo.Click += new System.EventHandler(this.btnCargarArchivo_Click);
            // 
            // txtVistaPrevia
            // 
            this.txtVistaPrevia.Location = new System.Drawing.Point(12, 36);
            this.txtVistaPrevia.Multiline = true;
            this.txtVistaPrevia.Name = "txtVistaPrevia";
            this.txtVistaPrevia.ReadOnly = true;
            this.txtVistaPrevia.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtVistaPrevia.Size = new System.Drawing.Size(667, 402);
            this.txtVistaPrevia.TabIndex = 1;
            // 
            // btnContinuar
            // 
            this.btnContinuar.Enabled = false;
            this.btnContinuar.Location = new System.Drawing.Point(700, 65);
            this.btnContinuar.Name = "btnContinuar";
            this.btnContinuar.Size = new System.Drawing.Size(75, 23);
            this.btnContinuar.TabIndex = 2;
            this.btnContinuar.Text = "Continuar";
            this.btnContinuar.UseVisualStyleBackColor = true;
            this.btnContinuar.Click += new System.EventHandler(this.btnContinuar_Click);
            // 
            // btnRoundRobin
            // 
            this.btnRoundRobin.Enabled = false;
            this.btnRoundRobin.Location = new System.Drawing.Point(700, 94);
            this.btnRoundRobin.Name = "btnRoundRobin";
            this.btnRoundRobin.Size = new System.Drawing.Size(88, 23);
            this.btnRoundRobin.TabIndex = 3;
            this.btnRoundRobin.Text = "Round-Robin";
            this.btnRoundRobin.UseVisualStyleBackColor = true;
            this.btnRoundRobin.Click += new System.EventHandler(this.btnRoundRobin_Click);
            // 
            // btnDestroyer
            // 
            this.btnDestroyer.Enabled = false;
            this.btnDestroyer.Location = new System.Drawing.Point(700, 123);
            this.btnDestroyer.Name = "btnDestroyer";
            this.btnDestroyer.Size = new System.Drawing.Size(88, 23);
            this.btnDestroyer.TabIndex = 4;
            this.btnDestroyer.Text = "Destroyer";
            this.btnDestroyer.UseVisualStyleBackColor = true;
            this.btnDestroyer.Click += new System.EventHandler(this.btnDestroyer_Click);
            // 
            // btnStoryBuilder
            // 
            this.btnStoryBuilder.Enabled = false;
            this.btnStoryBuilder.Location = new System.Drawing.Point(700, 152);
            this.btnStoryBuilder.Name = "btnStoryBuilder";
            this.btnStoryBuilder.Size = new System.Drawing.Size(88, 23);
            this.btnStoryBuilder.TabIndex = 5;
            this.btnStoryBuilder.Text = "StoryBuilder";
            this.btnStoryBuilder.UseVisualStyleBackColor = true;
            this.btnStoryBuilder.Click += new System.EventHandler(this.btnStoryBuilder_Click);
            // 
            // btnCarrusel
            // 
            this.btnCarrusel.Enabled = false;
            this.btnCarrusel.Location = new System.Drawing.Point(700, 181);
            this.btnCarrusel.Name = "btnCarrusel";
            this.btnCarrusel.Size = new System.Drawing.Size(88, 23);
            this.btnCarrusel.TabIndex = 6;
            this.btnCarrusel.Text = "Carrusel";
            this.btnCarrusel.UseVisualStyleBackColor = true;
            this.btnCarrusel.Click += new System.EventHandler(this.btnCarrusel_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCarrusel);
            this.Controls.Add(this.btnStoryBuilder);
            this.Controls.Add(this.btnDestroyer);
            this.Controls.Add(this.btnRoundRobin);
            this.Controls.Add(this.btnContinuar);
            this.Controls.Add(this.txtVistaPrevia);
            this.Controls.Add(this.btnCargarArchivo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCargarArchivo;
        private System.Windows.Forms.TextBox txtVistaPrevia;
        private System.Windows.Forms.Button btnContinuar;
        private System.Windows.Forms.Button btnRoundRobin;
        private System.Windows.Forms.Button btnDestroyer;
        private System.Windows.Forms.Button btnStoryBuilder;
        private System.Windows.Forms.Button btnCarrusel;
    }
}

