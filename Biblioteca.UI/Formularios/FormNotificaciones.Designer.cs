namespace Biblioteca.UI.Formularios
{
    partial class FormNotificaciones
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
            this.lblFiltro = new System.Windows.Forms.Label();
            this.cboEstado = new System.Windows.Forms.ComboBox();
            this.lblUltimoEnvio = new System.Windows.Forms.Label();
            this.btnEnviarPendientes = new System.Windows.Forms.Button();
            this.btnEnviarSeleccionado = new System.Windows.Forms.Button();
            this.dgvNotificaciones = new System.Windows.Forms.DataGridView();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLector = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLibro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotificaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFiltro
            // 
            this.lblFiltro.AutoSize = true;
            this.lblFiltro.BackColor = System.Drawing.Color.Transparent;
            this.lblFiltro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblFiltro.Location = new System.Drawing.Point(32, 30);
            this.lblFiltro.Name = "lblFiltro";
            this.lblFiltro.Size = new System.Drawing.Size(61, 19);
            this.lblFiltro.TabIndex = 0;
            this.lblFiltro.Text = "Mostrar:";
            // 
            // cboEstado
            // 
            this.cboEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboEstado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.cboEstado.FormattingEnabled = true;
            this.cboEstado.Items.AddRange(new object[] {
            "Todas",
            "Enviadas",
            "Con error"});
            this.cboEstado.Location = new System.Drawing.Point(100, 26);
            this.cboEstado.Name = "cboEstado";
            this.cboEstado.Size = new System.Drawing.Size(160, 25);
            this.cboEstado.TabIndex = 0;
            this.cboEstado.SelectedIndexChanged += new System.EventHandler(this.cboEstado_SelectedIndexChanged);
            // 
            // lblUltimoEnvio
            // 
            this.lblUltimoEnvio.AutoSize = true;
            this.lblUltimoEnvio.BackColor = System.Drawing.Color.Transparent;
            this.lblUltimoEnvio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUltimoEnvio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblUltimoEnvio.Location = new System.Drawing.Point(280, 30);
            this.lblUltimoEnvio.Name = "lblUltimoEnvio";
            this.lblUltimoEnvio.Size = new System.Drawing.Size(100, 19);
            this.lblUltimoEnvio.TabIndex = 1;
            this.lblUltimoEnvio.Text = "Último envío: -";
            // 
            // btnEnviarPendientes
            // 
            this.btnEnviarPendientes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnviarPendientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEnviarPendientes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviarPendientes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEnviarPendientes.FlatAppearance.BorderSize = 0;
            this.btnEnviarPendientes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEnviarPendientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviarPendientes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEnviarPendientes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(213)))), ((int)(((byte)(195)))));
            this.btnEnviarPendientes.Location = new System.Drawing.Point(772, 23);
            this.btnEnviarPendientes.Name = "btnEnviarPendientes";
            this.btnEnviarPendientes.Size = new System.Drawing.Size(220, 32);
            this.btnEnviarPendientes.TabIndex = 1;
            this.btnEnviarPendientes.Text = "Enviar avisos pendientes";
            this.btnEnviarPendientes.UseVisualStyleBackColor = false;
            this.btnEnviarPendientes.Click += new System.EventHandler(this.btnEnviarPendientes_Click);
            // 
            // btnEnviarSeleccionado
            // 
            this.btnEnviarSeleccionado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnviarSeleccionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(213)))), ((int)(((byte)(195)))));
            this.btnEnviarSeleccionado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviarSeleccionado.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEnviarSeleccionado.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnEnviarSeleccionado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviarSeleccionado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEnviarSeleccionado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEnviarSeleccionado.Location = new System.Drawing.Point(582, 23);
            this.btnEnviarSeleccionado.Name = "btnEnviarSeleccionado";
            this.btnEnviarSeleccionado.Size = new System.Drawing.Size(180, 32);
            this.btnEnviarSeleccionado.TabIndex = 2;
            this.btnEnviarSeleccionado.Text = "Reenviar al elegido";
            this.btnEnviarSeleccionado.UseVisualStyleBackColor = false;
            this.btnEnviarSeleccionado.Click += new System.EventHandler(this.btnEnviarSeleccionado_Click);
            // 
            // dgvNotificaciones
            // 
            this.dgvNotificaciones.AllowUserToAddRows = false;
            this.dgvNotificaciones.AllowUserToDeleteRows = false;
            this.dgvNotificaciones.AllowUserToResizeRows = false;
            this.dgvNotificaciones.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvNotificaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotificaciones.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.dgvNotificaciones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNotificaciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFecha,
            this.colLector,
            this.colEmail,
            this.colLibro,
            this.colVence,
            this.colEstado});
            this.dgvNotificaciones.Location = new System.Drawing.Point(32, 70);
            this.dgvNotificaciones.MultiSelect = false;
            this.dgvNotificaciones.Name = "dgvNotificaciones";
            this.dgvNotificaciones.ReadOnly = true;
            this.dgvNotificaciones.RowHeadersVisible = false;
            this.dgvNotificaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotificaciones.Size = new System.Drawing.Size(960, 554);
            this.dgvNotificaciones.TabIndex = 3;
            this.dgvNotificaciones.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvNotificaciones_CellFormatting);
            this.dgvNotificaciones.SelectionChanged += new System.EventHandler(this.dgvNotificaciones_SelectionChanged);
            // 
            // colFecha
            // 
            this.colFecha.FillWeight = 90F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            // 
            // colLector
            // 
            this.colLector.FillWeight = 120F;
            this.colLector.HeaderText = "Lector";
            this.colLector.Name = "colLector";
            this.colLector.ReadOnly = true;
            // 
            // colEmail
            // 
            this.colEmail.FillWeight = 150F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            // 
            // colLibro
            // 
            this.colLibro.FillWeight = 170F;
            this.colLibro.HeaderText = "Libro";
            this.colLibro.Name = "colLibro";
            this.colLibro.ReadOnly = true;
            // 
            // colVence
            // 
            this.colVence.FillWeight = 60F;
            this.colVence.HeaderText = "Vence";
            this.colVence.Name = "colVence";
            this.colVence.ReadOnly = true;
            // 
            // colEstado
            // 
            this.colEstado.FillWeight = 70F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            // 
            // FormNotificaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(213)))), ((int)(((byte)(195)))));
            this.ClientSize = new System.Drawing.Size(1024, 656);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.cboEstado);
            this.Controls.Add(this.lblUltimoEnvio);
            this.Controls.Add(this.btnEnviarPendientes);
            this.Controls.Add(this.btnEnviarSeleccionado);
            this.Controls.Add(this.dgvNotificaciones);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.Name = "FormNotificaciones";
            this.Text = "Notificaciones";
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotificaciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Label lblUltimoEnvio;
        private System.Windows.Forms.Button btnEnviarPendientes;
        private System.Windows.Forms.Button btnEnviarSeleccionado;
        private System.Windows.Forms.DataGridView dgvNotificaciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLector;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLibro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVence;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
    }
}
