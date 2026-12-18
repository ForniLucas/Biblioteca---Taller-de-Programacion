namespace Biblioteca.UI.Formularios
{
    partial class FormUsuarios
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
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDni = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPuntaje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFicha = new System.Windows.Forms.Panel();
            this.pnlPapel = new System.Windows.Forms.Panel();
            this.lblNombre = new System.Windows.Forms.Label();
            this.pnlDatos = new System.Windows.Forms.Panel();
            this.lblDni = new System.Windows.Forms.Label();
            this.lblBaja = new System.Windows.Forms.Label();
            this.pnlRenglon = new System.Windows.Forms.Panel();
            this.lblEmailTitulo = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblTelefonoTitulo = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblPuntajeTitulo = new System.Windows.Forms.Label();
            this.lblPuntaje = new System.Windows.Forms.Label();
            this.lblPlazo = new System.Windows.Forms.Label();
            this.lblPrestamosTitulo = new System.Windows.Forms.Label();
            this.flpPrestamos = new System.Windows.Forms.FlowLayoutPanel();
            this.picBuho = new System.Windows.Forms.PictureBox();
            this.pnlAcciones = new System.Windows.Forms.Panel();
            this.btnBaja = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuho)).BeginInit();
            this.pnlFicha.SuspendLayout();
            this.pnlPapel.SuspendLayout();
            this.pnlDatos.SuspendLayout();
            this.pnlAcciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.BackColor = System.Drawing.Color.Transparent;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblBuscar.Location = new System.Drawing.Point(22, 18);
            this.lblBuscar.Text = "Buscar usuario";
            this.lblBuscar.Name = "lblBuscar";
            // 
            // txtBuscar
            // 
            this.txtBuscar.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscar.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.txtBuscar.Location = new System.Drawing.Point(24, 38);
            this.txtBuscar.Size = new System.Drawing.Size(428, 25);
            this.txtBuscar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.TabIndex = 0;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // btnNuevo
            // 
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnNuevo.Location = new System.Drawing.Point(466, 32);
            this.btnNuevo.Size = new System.Drawing.Size(150, 31);
            this.btnNuevo.Text = "NUEVO USUARIO";
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.TabIndex = 1;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // dgvUsuarios
            // 
            this.dgvUsuarios.AllowUserToAddRows = false;
            this.dgvUsuarios.AllowUserToDeleteRows = false;
            this.dgvUsuarios.AllowUserToResizeRows = false;
            this.dgvUsuarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsuarios.BackgroundColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.dgvUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsuarios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNombre,
            this.colDni,
            this.colPuntaje,
            this.colEstado});
            this.dgvUsuarios.Location = new System.Drawing.Point(24, 74);
            this.dgvUsuarios.MultiSelect = false;
            this.dgvUsuarios.ReadOnly = true;
            this.dgvUsuarios.RowHeadersVisible = false;
            this.dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsuarios.Size = new System.Drawing.Size(592, 558);
            this.dgvUsuarios.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.TabIndex = 2;
            this.dgvUsuarios.SelectionChanged += new System.EventHandler(this.dgvUsuarios_SelectionChanged);
            // 
            // colNombre
            // 
            this.colNombre.FillWeight = 200F;
            this.colNombre.HeaderText = "Apellido y nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            // 
            // colDni
            // 
            this.colDni.FillWeight = 90F;
            this.colDni.HeaderText = "DNI";
            this.colDni.MinimumWidth = 95;
            this.colDni.Name = "colDni";
            this.colDni.ReadOnly = true;
            // 
            // colPuntaje
            // 
            this.colPuntaje.FillWeight = 70F;
            this.colPuntaje.HeaderText = "Puntaje";
            this.colPuntaje.MinimumWidth = 80;
            this.colPuntaje.Name = "colPuntaje";
            this.colPuntaje.ReadOnly = true;
            // 
            // colEstado
            // 
            this.colEstado.FillWeight = 80F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.MinimumWidth = 85;
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            // 
            // pnlFicha
            // 
            this.pnlFicha.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.pnlFicha.Location = new System.Drawing.Point(640, 20);
            this.pnlFicha.Padding = new System.Windows.Forms.Padding(6, 1, 1, 1);
            this.pnlFicha.Size = new System.Drawing.Size(360, 612);
            this.pnlFicha.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.pnlFicha.Controls.Add(this.pnlPapel);
            this.pnlFicha.Controls.Add(this.pnlAcciones);
            this.pnlFicha.Name = "pnlFicha";
            this.pnlFicha.TabIndex = 3;
            // 
            // pnlPapel
            // 
            this.pnlPapel.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.pnlPapel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPapel.Location = new System.Drawing.Point(6, 1);
            this.pnlPapel.Size = new System.Drawing.Size(353, 540);
            this.pnlPapel.Controls.Add(this.lblNombre);
            this.pnlPapel.Controls.Add(this.pnlDatos);
            this.pnlPapel.Controls.Add(this.picBuho);
            this.pnlPapel.Name = "pnlPapel";
            this.pnlPapel.TabIndex = 0;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoEllipsis = true;
            this.lblNombre.BackColor = System.Drawing.Color.Transparent;
            this.lblNombre.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblNombre.Location = new System.Drawing.Point(18, 18);
            this.lblNombre.Size = new System.Drawing.Size(317, 23);
            this.lblNombre.UseMnemonic = false;
            this.lblNombre.Name = "lblNombre";
            // 
            // pnlDatos
            // 
            this.pnlDatos.BackColor = System.Drawing.Color.Transparent;
            this.pnlDatos.Location = new System.Drawing.Point(0, 42);
            this.pnlDatos.Size = new System.Drawing.Size(353, 420);
            this.pnlDatos.Controls.Add(this.lblDni);
            this.pnlDatos.Controls.Add(this.lblBaja);
            this.pnlDatos.Controls.Add(this.pnlRenglon);
            this.pnlDatos.Controls.Add(this.lblEmailTitulo);
            this.pnlDatos.Controls.Add(this.lblEmail);
            this.pnlDatos.Controls.Add(this.lblTelefonoTitulo);
            this.pnlDatos.Controls.Add(this.lblTelefono);
            this.pnlDatos.Controls.Add(this.lblPuntajeTitulo);
            this.pnlDatos.Controls.Add(this.lblPuntaje);
            this.pnlDatos.Controls.Add(this.lblPlazo);
            this.pnlDatos.Controls.Add(this.lblPrestamosTitulo);
            this.pnlDatos.Controls.Add(this.flpPrestamos);
            this.pnlDatos.Name = "pnlDatos";
            // 
            // lblDni
            // 
            this.lblDni.AutoSize = true;
            this.lblDni.BackColor = System.Drawing.Color.Transparent;
            this.lblDni.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDni.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblDni.Location = new System.Drawing.Point(20, 2);
            this.lblDni.UseMnemonic = false;
            this.lblDni.Name = "lblDni";
            // 
            // lblBaja
            // 
            this.lblBaja.BackColor = System.Drawing.Color.Transparent;
            this.lblBaja.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBaja.ForeColor = System.Drawing.Color.FromArgb(204, 0, 0);
            this.lblBaja.Location = new System.Drawing.Point(181, 2);
            this.lblBaja.Size = new System.Drawing.Size(150, 17);
            this.lblBaja.Text = "De baja";
            this.lblBaja.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblBaja.Visible = false;
            this.lblBaja.Name = "lblBaja";
            // 
            // pnlRenglon
            // 
            this.pnlRenglon.BackColor = System.Drawing.Color.FromArgb(180, 167, 148);
            this.pnlRenglon.Location = new System.Drawing.Point(22, 24);
            this.pnlRenglon.Size = new System.Drawing.Size(309, 1);
            this.pnlRenglon.Name = "pnlRenglon";
            // 
            // lblEmailTitulo
            // 
            this.lblEmailTitulo.AutoSize = true;
            this.lblEmailTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblEmailTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmailTitulo.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblEmailTitulo.Location = new System.Drawing.Point(20, 38);
            this.lblEmailTitulo.Text = "Email";
            this.lblEmailTitulo.Name = "lblEmailTitulo";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoEllipsis = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblEmail.Location = new System.Drawing.Point(20, 56);
            this.lblEmail.Size = new System.Drawing.Size(311, 19);
            this.lblEmail.UseMnemonic = false;
            this.lblEmail.Name = "lblEmail";
            // 
            // lblTelefonoTitulo
            // 
            this.lblTelefonoTitulo.AutoSize = true;
            this.lblTelefonoTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTelefonoTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefonoTitulo.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblTelefonoTitulo.Location = new System.Drawing.Point(20, 86);
            this.lblTelefonoTitulo.Text = "Teléfono";
            this.lblTelefonoTitulo.Name = "lblTelefonoTitulo";
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoEllipsis = true;
            this.lblTelefono.BackColor = System.Drawing.Color.Transparent;
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblTelefono.Location = new System.Drawing.Point(20, 104);
            this.lblTelefono.Size = new System.Drawing.Size(311, 19);
            this.lblTelefono.UseMnemonic = false;
            this.lblTelefono.Name = "lblTelefono";
            // 
            // lblPuntajeTitulo
            // 
            this.lblPuntajeTitulo.AutoSize = true;
            this.lblPuntajeTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblPuntajeTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPuntajeTitulo.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblPuntajeTitulo.Location = new System.Drawing.Point(20, 138);
            this.lblPuntajeTitulo.Text = "Puntaje";
            this.lblPuntajeTitulo.Name = "lblPuntajeTitulo";
            // 
            // lblPuntaje
            // 
            this.lblPuntaje.AutoSize = true;
            this.lblPuntaje.BackColor = System.Drawing.Color.Transparent;
            this.lblPuntaje.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblPuntaje.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblPuntaje.Location = new System.Drawing.Point(17, 155);
            this.lblPuntaje.Name = "lblPuntaje";
            // 
            // lblPlazo
            // 
            this.lblPlazo.AutoSize = true;
            this.lblPlazo.BackColor = System.Drawing.Color.Transparent;
            this.lblPlazo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlazo.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblPlazo.Location = new System.Drawing.Point(20, 190);
            this.lblPlazo.MaximumSize = new System.Drawing.Size(311, 0);
            this.lblPlazo.Name = "lblPlazo";
            // 
            // lblPrestamosTitulo
            // 
            this.lblPrestamosTitulo.AutoSize = true;
            this.lblPrestamosTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblPrestamosTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrestamosTitulo.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblPrestamosTitulo.Location = new System.Drawing.Point(20, 238);
            this.lblPrestamosTitulo.Text = "Libros prestados";
            this.lblPrestamosTitulo.Name = "lblPrestamosTitulo";
            // 
            // flpPrestamos
            // 
            this.flpPrestamos.BackColor = System.Drawing.Color.Transparent;
            this.flpPrestamos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpPrestamos.Location = new System.Drawing.Point(20, 258);
            this.flpPrestamos.Size = new System.Drawing.Size(311, 150);
            this.flpPrestamos.WrapContents = false;
            this.flpPrestamos.Name = "flpPrestamos";
            // 
            // picBuho
            // 
            this.picBuho.BackColor = System.Drawing.Color.Transparent;
            this.picBuho.Location = new System.Drawing.Point(66, 110);
            this.picBuho.Size = new System.Drawing.Size(220, 220);
            this.picBuho.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBuho.TabStop = false;
            this.picBuho.Visible = false;
            this.picBuho.Name = "picBuho";
            // 
            // pnlAcciones
            // 
            this.pnlAcciones.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAcciones.Location = new System.Drawing.Point(6, 541);
            this.pnlAcciones.Size = new System.Drawing.Size(353, 70);
            this.pnlAcciones.Controls.Add(this.btnBaja);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.TabIndex = 1;
            // 
            // btnBaja
            // 
            this.btnBaja.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.btnBaja.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBaja.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnBaja.FlatAppearance.BorderSize = 1;
            this.btnBaja.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 204, 204);
            this.btnBaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaja.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBaja.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnBaja.Location = new System.Drawing.Point(22, 14);
            this.btnBaja.Size = new System.Drawing.Size(309, 34);
            this.btnBaja.Text = "Dar de baja";
            this.btnBaja.UseVisualStyleBackColor = false;
            this.btnBaja.Name = "btnBaja";
            this.btnBaja.TabIndex = 0;
            this.btnBaja.Click += new System.EventHandler(this.btnBaja_Click);
            // 
            // FormUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.ClientSize = new System.Drawing.Size(1024, 656);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.Name = "FormUsuarios";
            this.Text = "Usuarios";
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.dgvUsuarios);
            this.Controls.Add(this.pnlFicha);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBuho)).EndInit();
            this.pnlDatos.ResumeLayout(false);
            this.pnlDatos.PerformLayout();
            this.pnlPapel.ResumeLayout(false);
            this.pnlAcciones.ResumeLayout(false);
            this.pnlFicha.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPuntaje;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Panel pnlFicha;
        private System.Windows.Forms.Panel pnlPapel;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Panel pnlDatos;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.Label lblBaja;
        private System.Windows.Forms.Panel pnlRenglon;
        private System.Windows.Forms.Label lblEmailTitulo;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblTelefonoTitulo;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblPuntajeTitulo;
        private System.Windows.Forms.Label lblPuntaje;
        private System.Windows.Forms.Label lblPlazo;
        private System.Windows.Forms.Label lblPrestamosTitulo;
        private System.Windows.Forms.FlowLayoutPanel flpPrestamos;
        private System.Windows.Forms.PictureBox picBuho;
        private System.Windows.Forms.Panel pnlAcciones;
        private System.Windows.Forms.Button btnBaja;
    }
}
