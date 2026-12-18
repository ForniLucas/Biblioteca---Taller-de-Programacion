namespace Biblioteca.UI.Formularios
{
    partial class FormInicio
    {
        /// <summary>Variable del diseñador</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Limpia los recursos que se estén usando.</summary>
     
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
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.pnlTarjetaActivos = new System.Windows.Forms.Panel();
            this.lblValorActivos = new System.Windows.Forms.Label();
            this.lblCaptionActivos = new System.Windows.Forms.Label();
            this.pnlTarjetaVencen = new System.Windows.Forms.Panel();
            this.lblValorVencen = new System.Windows.Forms.Label();
            this.lblCaptionVencen = new System.Windows.Forms.Label();
            this.pnlTarjetaLibros = new System.Windows.Forms.Panel();
            this.lblValorLibros = new System.Windows.Forms.Label();
            this.lblCaptionLibros = new System.Windows.Forms.Label();
            this.pnlTarjetaUsuarios = new System.Windows.Forms.Panel();
            this.lblValorUsuarios = new System.Windows.Forms.Label();
            this.lblCaptionUsuarios = new System.Windows.Forms.Label();
            this.lblAccesos = new System.Windows.Forms.Label();
            this.btnAccesoPrestamo = new System.Windows.Forms.Button();
            this.btnAccesoDevolucion = new System.Windows.Forms.Button();
            this.btnAccesoReporte = new System.Windows.Forms.Button();
            this.picBuho = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picBuho)).BeginInit();
            this.pnlTarjetaActivos.SuspendLayout();
            this.pnlTarjetaVencen.SuspendLayout();
            this.pnlTarjetaLibros.SuspendLayout();
            this.pnlTarjetaUsuarios.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.BackColor = System.Drawing.Color.Transparent;
            this.lblBienvenida.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblBienvenida.Location = new System.Drawing.Point(32, 24);
            this.lblBienvenida.Text = "¡Hola!";
            this.lblBienvenida.Name = "lblBienvenida";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.BackColor = System.Drawing.Color.Transparent;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblFecha.Location = new System.Drawing.Point(35, 76);
            this.lblFecha.Text = "Hoy es ...";
            this.lblFecha.Name = "lblFecha";
            // 
            // pnlTarjetaActivos
            // 
            this.pnlTarjetaActivos.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.pnlTarjetaActivos.Location = new System.Drawing.Point(32, 130);
            this.pnlTarjetaActivos.Size = new System.Drawing.Size(150, 120);
            this.pnlTarjetaActivos.Controls.Add(this.lblValorActivos);
            this.pnlTarjetaActivos.Controls.Add(this.lblCaptionActivos);
            this.pnlTarjetaActivos.Name = "pnlTarjetaActivos";
            // 
            // lblValorActivos
            // 
            this.lblValorActivos.AutoSize = true;
            this.lblValorActivos.BackColor = System.Drawing.Color.Transparent;
            this.lblValorActivos.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblValorActivos.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblValorActivos.Location = new System.Drawing.Point(14, 12);
            this.lblValorActivos.Text = "0";
            this.lblValorActivos.Name = "lblValorActivos";
            // 
            // lblCaptionActivos
            // 
            this.lblCaptionActivos.AutoSize = true;
            this.lblCaptionActivos.BackColor = System.Drawing.Color.Transparent;
            this.lblCaptionActivos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCaptionActivos.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblCaptionActivos.Location = new System.Drawing.Point(16, 80);
            this.lblCaptionActivos.Text = "Préstamos activos";
            this.lblCaptionActivos.Name = "lblCaptionActivos";
            // 
            // pnlTarjetaVencen
            // 
            this.pnlTarjetaVencen.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.pnlTarjetaVencen.Location = new System.Drawing.Point(198, 130);
            this.pnlTarjetaVencen.Size = new System.Drawing.Size(150, 120);
            this.pnlTarjetaVencen.Controls.Add(this.lblValorVencen);
            this.pnlTarjetaVencen.Controls.Add(this.lblCaptionVencen);
            this.pnlTarjetaVencen.Name = "pnlTarjetaVencen";
            // 
            // lblValorVencen
            // 
            this.lblValorVencen.AutoSize = true;
            this.lblValorVencen.BackColor = System.Drawing.Color.Transparent;
            this.lblValorVencen.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblValorVencen.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblValorVencen.Location = new System.Drawing.Point(14, 12);
            this.lblValorVencen.Text = "0";
            this.lblValorVencen.Name = "lblValorVencen";
            // 
            // lblCaptionVencen
            // 
            this.lblCaptionVencen.AutoSize = true;
            this.lblCaptionVencen.BackColor = System.Drawing.Color.Transparent;
            this.lblCaptionVencen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCaptionVencen.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblCaptionVencen.Location = new System.Drawing.Point(16, 80);
            this.lblCaptionVencen.Text = "Vencen en 7 días";
            this.lblCaptionVencen.Name = "lblCaptionVencen";
            // 
            // pnlTarjetaLibros
            // 
            this.pnlTarjetaLibros.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.pnlTarjetaLibros.Location = new System.Drawing.Point(364, 130);
            this.pnlTarjetaLibros.Size = new System.Drawing.Size(150, 120);
            this.pnlTarjetaLibros.Controls.Add(this.lblValorLibros);
            this.pnlTarjetaLibros.Controls.Add(this.lblCaptionLibros);
            this.pnlTarjetaLibros.Name = "pnlTarjetaLibros";
            // 
            // lblValorLibros
            // 
            this.lblValorLibros.AutoSize = true;
            this.lblValorLibros.BackColor = System.Drawing.Color.Transparent;
            this.lblValorLibros.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblValorLibros.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblValorLibros.Location = new System.Drawing.Point(14, 12);
            this.lblValorLibros.Text = "0";
            this.lblValorLibros.Name = "lblValorLibros";
            // 
            // lblCaptionLibros
            // 
            this.lblCaptionLibros.AutoSize = true;
            this.lblCaptionLibros.BackColor = System.Drawing.Color.Transparent;
            this.lblCaptionLibros.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCaptionLibros.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblCaptionLibros.Location = new System.Drawing.Point(16, 80);
            this.lblCaptionLibros.Text = "Libros en catálogo";
            this.lblCaptionLibros.Name = "lblCaptionLibros";
            // 
            // pnlTarjetaUsuarios
            // 
            this.pnlTarjetaUsuarios.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.pnlTarjetaUsuarios.Location = new System.Drawing.Point(530, 130);
            this.pnlTarjetaUsuarios.Size = new System.Drawing.Size(150, 120);
            this.pnlTarjetaUsuarios.Controls.Add(this.lblValorUsuarios);
            this.pnlTarjetaUsuarios.Controls.Add(this.lblCaptionUsuarios);
            this.pnlTarjetaUsuarios.Name = "pnlTarjetaUsuarios";
            // 
            // lblValorUsuarios
            // 
            this.lblValorUsuarios.AutoSize = true;
            this.lblValorUsuarios.BackColor = System.Drawing.Color.Transparent;
            this.lblValorUsuarios.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblValorUsuarios.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblValorUsuarios.Location = new System.Drawing.Point(14, 12);
            this.lblValorUsuarios.Text = "0";
            this.lblValorUsuarios.Name = "lblValorUsuarios";
            // 
            // lblCaptionUsuarios
            // 
            this.lblCaptionUsuarios.AutoSize = true;
            this.lblCaptionUsuarios.BackColor = System.Drawing.Color.Transparent;
            this.lblCaptionUsuarios.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCaptionUsuarios.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblCaptionUsuarios.Location = new System.Drawing.Point(16, 80);
            this.lblCaptionUsuarios.Text = "Usuarios registrados";
            this.lblCaptionUsuarios.Name = "lblCaptionUsuarios";
            // 
            // lblAccesos
            // 
            this.lblAccesos.AutoSize = true;
            this.lblAccesos.BackColor = System.Drawing.Color.Transparent;
            this.lblAccesos.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblAccesos.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblAccesos.Location = new System.Drawing.Point(32, 290);
            this.lblAccesos.Text = "Accesos rápidos";
            this.lblAccesos.Name = "lblAccesos";
            // 
            // btnAccesoPrestamo
            // 
            this.btnAccesoPrestamo.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnAccesoPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccesoPrestamo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnAccesoPrestamo.FlatAppearance.BorderSize = 0;
            this.btnAccesoPrestamo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnAccesoPrestamo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccesoPrestamo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAccesoPrestamo.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnAccesoPrestamo.Location = new System.Drawing.Point(32, 330);
            this.btnAccesoPrestamo.Size = new System.Drawing.Size(310, 48);
            this.btnAccesoPrestamo.Text = "Registrar un préstamo";
            this.btnAccesoPrestamo.UseVisualStyleBackColor = false;
            this.btnAccesoPrestamo.Name = "btnAccesoPrestamo";
            this.btnAccesoPrestamo.TabIndex = 0;
            this.btnAccesoPrestamo.Click += new System.EventHandler(this.btnAccesoPrestamo_Click);
            // 
            // btnAccesoDevolucion
            // 
            this.btnAccesoDevolucion.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnAccesoDevolucion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccesoDevolucion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnAccesoDevolucion.FlatAppearance.BorderSize = 0;
            this.btnAccesoDevolucion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnAccesoDevolucion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccesoDevolucion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAccesoDevolucion.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnAccesoDevolucion.Location = new System.Drawing.Point(32, 390);
            this.btnAccesoDevolucion.Size = new System.Drawing.Size(310, 48);
            this.btnAccesoDevolucion.Text = "Registrar una devolución";
            this.btnAccesoDevolucion.UseVisualStyleBackColor = false;
            this.btnAccesoDevolucion.Name = "btnAccesoDevolucion";
            this.btnAccesoDevolucion.TabIndex = 1;
            this.btnAccesoDevolucion.Click += new System.EventHandler(this.btnAccesoDevolucion_Click);
            // 
            // btnAccesoReporte
            // 
            this.btnAccesoReporte.BackColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnAccesoReporte.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccesoReporte.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnAccesoReporte.FlatAppearance.BorderSize = 1;
            this.btnAccesoReporte.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 204, 204);
            this.btnAccesoReporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccesoReporte.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAccesoReporte.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnAccesoReporte.Location = new System.Drawing.Point(32, 450);
            this.btnAccesoReporte.Size = new System.Drawing.Size(310, 48);
            this.btnAccesoReporte.Text = "Ver próximos a vencer";
            this.btnAccesoReporte.UseVisualStyleBackColor = false;
            this.btnAccesoReporte.Name = "btnAccesoReporte";
            this.btnAccesoReporte.TabIndex = 2;
            this.btnAccesoReporte.Click += new System.EventHandler(this.btnAccesoReporte_Click);
            // 
            // picBuho
            // 
            this.picBuho.BackColor = System.Drawing.Color.Transparent;
            this.picBuho.Location = new System.Drawing.Point(700, 120);
            this.picBuho.Size = new System.Drawing.Size(290, 380);
            this.picBuho.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBuho.TabStop = false;
            this.picBuho.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.picBuho.Name = "picBuho";
            // 
            // FormInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.ClientSize = new System.Drawing.Size(1024, 656);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.Name = "FormInicio";
            this.Text = "Inicio";
            this.Controls.Add(this.lblBienvenida);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.pnlTarjetaActivos);
            this.Controls.Add(this.pnlTarjetaVencen);
            this.Controls.Add(this.pnlTarjetaLibros);
            this.Controls.Add(this.pnlTarjetaUsuarios);
            this.Controls.Add(this.lblAccesos);
            this.Controls.Add(this.btnAccesoPrestamo);
            this.Controls.Add(this.btnAccesoDevolucion);
            this.Controls.Add(this.btnAccesoReporte);
            this.Controls.Add(this.picBuho);
            ((System.ComponentModel.ISupportInitialize)(this.picBuho)).EndInit();
            this.pnlTarjetaActivos.ResumeLayout(false);
            this.pnlTarjetaActivos.PerformLayout();
            this.pnlTarjetaVencen.ResumeLayout(false);
            this.pnlTarjetaVencen.PerformLayout();
            this.pnlTarjetaLibros.ResumeLayout(false);
            this.pnlTarjetaLibros.PerformLayout();
            this.pnlTarjetaUsuarios.ResumeLayout(false);
            this.pnlTarjetaUsuarios.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Panel pnlTarjetaActivos;
        private System.Windows.Forms.Label lblValorActivos;
        private System.Windows.Forms.Label lblCaptionActivos;
        private System.Windows.Forms.Panel pnlTarjetaVencen;
        private System.Windows.Forms.Label lblValorVencen;
        private System.Windows.Forms.Label lblCaptionVencen;
        private System.Windows.Forms.Panel pnlTarjetaLibros;
        private System.Windows.Forms.Label lblValorLibros;
        private System.Windows.Forms.Label lblCaptionLibros;
        private System.Windows.Forms.Panel pnlTarjetaUsuarios;
        private System.Windows.Forms.Label lblValorUsuarios;
        private System.Windows.Forms.Label lblCaptionUsuarios;
        private System.Windows.Forms.Label lblAccesos;
        private System.Windows.Forms.Button btnAccesoPrestamo;
        private System.Windows.Forms.Button btnAccesoDevolucion;
        private System.Windows.Forms.Button btnAccesoReporte;
        private System.Windows.Forms.PictureBox picBuho;
    }
}
