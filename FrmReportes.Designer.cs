namespace SistemaBiblioteca
{
    partial class FrmReportes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTotalUsuarios = new System.Windows.Forms.Label();
            this.lblTotalLibros = new System.Windows.Forms.Label();
            this.lblLibrosPrestados = new System.Windows.Forms.Label();
            this.lblUsuarioMasPrestamos = new System.Windows.Forms.Label();
            this.btnReporte = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTotalUsuarios
            // 
            this.lblTotalUsuarios.AutoSize = true;
            this.lblTotalUsuarios.Location = new System.Drawing.Point(57, 76);
            this.lblTotalUsuarios.Name = "lblTotalUsuarios";
            this.lblTotalUsuarios.Size = new System.Drawing.Size(51, 13);
            this.lblTotalUsuarios.TabIndex = 0;
            this.lblTotalUsuarios.Text = "Usuarios:";
            // 
            // lblTotalLibros
            // 
            this.lblTotalLibros.AutoSize = true;
            this.lblTotalLibros.Location = new System.Drawing.Point(60, 120);
            this.lblTotalLibros.Name = "lblTotalLibros";
            this.lblTotalLibros.Size = new System.Drawing.Size(38, 13);
            this.lblTotalLibros.TabIndex = 1;
            this.lblTotalLibros.Text = "Libros:";
            // 
            // lblLibrosPrestados
            // 
            this.lblLibrosPrestados.AutoSize = true;
            this.lblLibrosPrestados.Location = new System.Drawing.Point(60, 165);
            this.lblLibrosPrestados.Name = "lblLibrosPrestados";
            this.lblLibrosPrestados.Size = new System.Drawing.Size(87, 13);
            this.lblLibrosPrestados.TabIndex = 2;
            this.lblLibrosPrestados.Text = "Libros prestados:";
            // 
            // lblUsuarioMasPrestamos
            // 
            this.lblUsuarioMasPrestamos.AutoSize = true;
            this.lblUsuarioMasPrestamos.Location = new System.Drawing.Point(60, 206);
            this.lblUsuarioMasPrestamos.Name = "lblUsuarioMasPrestamos";
            this.lblUsuarioMasPrestamos.Size = new System.Drawing.Size(140, 13);
            this.lblUsuarioMasPrestamos.TabIndex = 3;
            this.lblUsuarioMasPrestamos.Text = "Usuario con más prestamos:";
            // 
            // btnReporte
            // 
            this.btnReporte.Location = new System.Drawing.Point(60, 262);
            this.btnReporte.Name = "btnReporte";
            this.btnReporte.Size = new System.Drawing.Size(114, 23);
            this.btnReporte.TabIndex = 4;
            this.btnReporte.Text = "Generar reporte";
            this.btnReporte.UseVisualStyleBackColor = true;
            this.btnReporte.Click += new System.EventHandler(this.btnReporte_Click_1);
            // 
            // FrmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnReporte);
            this.Controls.Add(this.lblUsuarioMasPrestamos);
            this.Controls.Add(this.lblLibrosPrestados);
            this.Controls.Add(this.lblTotalLibros);
            this.Controls.Add(this.lblTotalUsuarios);
            this.Name = "FrmReportes";
            this.Text = "FrmReportes";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotalUsuarios;
        private System.Windows.Forms.Label lblTotalLibros;
        private System.Windows.Forms.Label lblLibrosPrestados;
        private System.Windows.Forms.Label lblUsuarioMasPrestamos;
        private System.Windows.Forms.Button btnReporte;
    }
}