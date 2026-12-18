namespace Biblioteca.UI.Formularios
{
    partial class FormPrincipal
    {
        /// <summary>Variable del diseñador </summary>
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
            this.components = new System.ComponentModel.Container();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlCabecera = new System.Windows.Forms.Panel();
            this.lblSeccion = new System.Windows.Forms.Label();
            this.lblUsuarioActual = new System.Windows.Forms.Label();
            this.pnlLineaCabecera = new System.Windows.Forms.Panel();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.btnInicio = new System.Windows.Forms.Button();
            this.btnLibros = new System.Windows.Forms.Button();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnPrestamo = new System.Windows.Forms.Button();
            this.btnDevolucion = new System.Windows.Forms.Button();
            this.btnReporte = new System.Windows.Forms.Button();
            this.btnNotificaciones = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContenido.SuspendLayout();
            this.pnlCabecera.SuspendLayout();
            this.pnlLineaCabecera.SuspendLayout();
            this.timerAvisos = new System.Windows.Forms.Timer(this.components);
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContenido
            // 
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.pnlContenido.Location = new System.Drawing.Point(240, 64);
            this.pnlContenido.Size = new System.Drawing.Size(1024, 696);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Name = "pnlContenido";
            // 
            // pnlCabecera
            // 
            this.pnlCabecera.BackColor = System.Drawing.Color.FromArgb(227, 212, 196);
            this.pnlCabecera.Location = new System.Drawing.Point(240, 0);
            this.pnlCabecera.Size = new System.Drawing.Size(1024, 64);
            this.pnlCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCabecera.Controls.Add(this.lblSeccion);
            this.pnlCabecera.Controls.Add(this.lblUsuarioActual);
            this.pnlCabecera.Controls.Add(this.pnlLineaCabecera);
            this.pnlCabecera.Name = "pnlCabecera";
            // 
            // lblSeccion
            // 
            this.lblSeccion.AutoSize = true;
            this.lblSeccion.BackColor = System.Drawing.Color.Transparent;
            this.lblSeccion.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblSeccion.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblSeccion.Location = new System.Drawing.Point(28, 14);
            this.lblSeccion.Text = "Inicio";
            this.lblSeccion.Name = "lblSeccion";
            // 
            // lblUsuarioActual
            // 
            this.lblUsuarioActual.AutoSize = false;
            this.lblUsuarioActual.BackColor = System.Drawing.Color.Transparent;
            this.lblUsuarioActual.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUsuarioActual.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblUsuarioActual.Location = new System.Drawing.Point(780, 24);
            this.lblUsuarioActual.Text = "Administrador";
            this.lblUsuarioActual.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblUsuarioActual.Size = new System.Drawing.Size(220, 20);
            this.lblUsuarioActual.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblUsuarioActual.Name = "lblUsuarioActual";
            // 
            // pnlLineaCabecera
            // 
            this.pnlLineaCabecera.BackColor = System.Drawing.Color.FromArgb(180, 167, 148);
            this.pnlLineaCabecera.Location = new System.Drawing.Point(0, 62);
            this.pnlLineaCabecera.Size = new System.Drawing.Size(1024, 2);
            this.pnlLineaCabecera.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaCabecera.Name = "pnlLineaCabecera";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Size = new System.Drawing.Size(240, 760);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Controls.Add(this.picLogo);
            this.pnlMenu.Controls.Add(this.lblMarca);
            this.pnlMenu.Controls.Add(this.btnInicio);
            this.pnlMenu.Controls.Add(this.btnLibros);
            this.pnlMenu.Controls.Add(this.btnUsuarios);
            this.pnlMenu.Controls.Add(this.btnPrestamo);
            this.pnlMenu.Controls.Add(this.btnDevolucion);
            this.pnlMenu.Controls.Add(this.btnReporte);
            this.pnlMenu.Controls.Add(this.btnNotificaciones);
            this.pnlMenu.Controls.Add(this.btnCerrarSesion);
            this.pnlMenu.Name = "pnlMenu";
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(70, 20);
            this.picLogo.Size = new System.Drawing.Size(100, 100);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.picLogo.Name = "picLogo";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = false;
            this.lblMarca.BackColor = System.Drawing.Color.Transparent;
            this.lblMarca.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.lblMarca.Location = new System.Drawing.Point(0, 126);
            this.lblMarca.Text = "Biblioteca";
            this.lblMarca.Size = new System.Drawing.Size(240, 34);
            this.lblMarca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMarca.Name = "lblMarca";
            // 
            // btnInicio
            // 
            this.btnInicio.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInicio.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnInicio.FlatAppearance.BorderSize = 0;
            this.btnInicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInicio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnInicio.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnInicio.Location = new System.Drawing.Point(0, 184);
            this.btnInicio.Size = new System.Drawing.Size(240, 46);
            this.btnInicio.Text = "Inicio";
            this.btnInicio.UseVisualStyleBackColor = false;
            this.btnInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInicio.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.TabIndex = 0;
            this.btnInicio.Click += new System.EventHandler(this.BotonMenu_Click);
            // 
            // btnLibros
            // 
            this.btnLibros.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnLibros.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLibros.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnLibros.FlatAppearance.BorderSize = 0;
            this.btnLibros.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnLibros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLibros.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLibros.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnLibros.Location = new System.Drawing.Point(0, 232);
            this.btnLibros.Size = new System.Drawing.Size(240, 46);
            this.btnLibros.Text = "Libros";
            this.btnLibros.UseVisualStyleBackColor = false;
            this.btnLibros.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLibros.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnLibros.Name = "btnLibros";
            this.btnLibros.TabIndex = 1;
            this.btnLibros.Click += new System.EventHandler(this.BotonMenu_Click);
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuarios.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnUsuarios.FlatAppearance.BorderSize = 0;
            this.btnUsuarios.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsuarios.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnUsuarios.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnUsuarios.Location = new System.Drawing.Point(0, 280);
            this.btnUsuarios.Size = new System.Drawing.Size(240, 46);
            this.btnUsuarios.Text = "Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = false;
            this.btnUsuarios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsuarios.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.TabIndex = 2;
            this.btnUsuarios.Click += new System.EventHandler(this.BotonMenu_Click);
            // 
            // btnPrestamo
            // 
            this.btnPrestamo.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnPrestamo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrestamo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnPrestamo.FlatAppearance.BorderSize = 0;
            this.btnPrestamo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnPrestamo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrestamo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPrestamo.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnPrestamo.Location = new System.Drawing.Point(0, 328);
            this.btnPrestamo.Size = new System.Drawing.Size(240, 46);
            this.btnPrestamo.Text = "Nuevo préstamo";
            this.btnPrestamo.UseVisualStyleBackColor = false;
            this.btnPrestamo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrestamo.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnPrestamo.Name = "btnPrestamo";
            this.btnPrestamo.TabIndex = 3;
            this.btnPrestamo.Click += new System.EventHandler(this.BotonMenu_Click);
            // 
            // btnDevolucion
            // 
            this.btnDevolucion.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnDevolucion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDevolucion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnDevolucion.FlatAppearance.BorderSize = 0;
            this.btnDevolucion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnDevolucion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDevolucion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDevolucion.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnDevolucion.Location = new System.Drawing.Point(0, 376);
            this.btnDevolucion.Size = new System.Drawing.Size(240, 46);
            this.btnDevolucion.Text = "Devoluciones";
            this.btnDevolucion.UseVisualStyleBackColor = false;
            this.btnDevolucion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDevolucion.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnDevolucion.Name = "btnDevolucion";
            this.btnDevolucion.TabIndex = 4;
            this.btnDevolucion.Click += new System.EventHandler(this.BotonMenu_Click);
            // 
            // btnReporte
            // 
            this.btnReporte.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnReporte.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReporte.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnReporte.FlatAppearance.BorderSize = 0;
            this.btnReporte.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnReporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReporte.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReporte.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnReporte.Location = new System.Drawing.Point(0, 424);
            this.btnReporte.Size = new System.Drawing.Size(240, 46);
            this.btnReporte.Text = "Próximos a vencer";
            this.btnReporte.UseVisualStyleBackColor = false;
            this.btnReporte.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReporte.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnReporte.Name = "btnReporte";
            this.btnReporte.TabIndex = 5;
            this.btnReporte.Click += new System.EventHandler(this.BotonMenu_Click);
            // 
            // btnNotificaciones
            // 
            this.btnNotificaciones.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnNotificaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNotificaciones.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnNotificaciones.FlatAppearance.BorderSize = 0;
            this.btnNotificaciones.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnNotificaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotificaciones.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNotificaciones.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnNotificaciones.Location = new System.Drawing.Point(0, 472);
            this.btnNotificaciones.Size = new System.Drawing.Size(240, 46);
            this.btnNotificaciones.Text = "Notificaciones";
            this.btnNotificaciones.UseVisualStyleBackColor = false;
            this.btnNotificaciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNotificaciones.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNotificaciones.Name = "btnNotificaciones";
            this.btnNotificaciones.TabIndex = 6;
            this.btnNotificaciones.Click += new System.EventHandler(this.BotonMenu_Click);
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnCerrarSesion.FlatAppearance.BorderSize = 0;
            this.btnCerrarSesion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.FromArgb(244, 204, 204);
            this.btnCerrarSesion.Location = new System.Drawing.Point(0, 704);
            this.btnCerrarSesion.Size = new System.Drawing.Size(240, 46);
            this.btnCerrarSesion.Text = "Cerrar sesión";
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrarSesion.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnCerrarSesion.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.TabIndex = 7;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // timerAvisos
            // 
            this.timerAvisos.Interval = 43200000;
            this.timerAvisos.Tick += new System.EventHandler(this.timerAvisos_Tick);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.ClientSize = new System.Drawing.Size(1264, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.Name = "FormPrincipal";
            this.Text = "Biblioteca - Gestión de préstamos";
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlCabecera);
            this.Controls.Add(this.pnlMenu);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            this.pnlCabecera.ResumeLayout(false);
            this.pnlCabecera.PerformLayout();
            this.pnlLineaCabecera.ResumeLayout(false);
            this.pnlLineaCabecera.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlCabecera;
        private System.Windows.Forms.Label lblSeccion;
        private System.Windows.Forms.Label lblUsuarioActual;
        private System.Windows.Forms.Panel pnlLineaCabecera;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Button btnLibros;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnPrestamo;
        private System.Windows.Forms.Button btnDevolucion;
        private System.Windows.Forms.Button btnReporte;
        private System.Windows.Forms.Button btnNotificaciones;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Timer timerAvisos;
    }
}
