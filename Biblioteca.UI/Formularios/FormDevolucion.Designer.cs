namespace Biblioteca.UI.Formularios
{
    partial class FormDevolucion
    {
        /// <summary>Variable del diseñador.</summary>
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
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.colLector = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLibro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEjemplar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.lblSeleccion = new System.Windows.Forms.Label();
            this.lblEstadoTitulo = new System.Windows.Forms.Label();
            this.rbBuenEstado = new System.Windows.Forms.RadioButton();
            this.rbMalEstado = new System.Windows.Forms.RadioButton();
            this.lblPuntosTitulo = new System.Windows.Forms.Label();
            this.lblPuntos = new System.Windows.Forms.Label();
            this.lblPuntosDetalle = new System.Windows.Forms.Label();
            this.btnRegistrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).BeginInit();
            this.pnlDetalle.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtBuscar
            // 
            this.txtBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.txtBuscar.Location = new System.Drawing.Point(32, 24);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(440, 25);
            this.txtBuscar.TabIndex = 0;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(213)))), ((int)(((byte)(195)))));
            this.btnBuscar.Location = new System.Drawing.Point(482, 23);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(118, 29);
            this.btnBuscar.TabIndex = 1;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // dgvPrestamos
            // 
            this.dgvPrestamos.AllowUserToAddRows = false;
            this.dgvPrestamos.AllowUserToDeleteRows = false;
            this.dgvPrestamos.AllowUserToResizeRows = false;
            this.dgvPrestamos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPrestamos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrestamos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.dgvPrestamos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPrestamos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLector,
            this.colLibro,
            this.colEjemplar,
            this.colVence,
            this.colMora});
            this.dgvPrestamos.Location = new System.Drawing.Point(32, 66);
            this.dgvPrestamos.MultiSelect = false;
            this.dgvPrestamos.Name = "dgvPrestamos";
            this.dgvPrestamos.ReadOnly = true;
            this.dgvPrestamos.RowHeadersVisible = false;
            this.dgvPrestamos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamos.Size = new System.Drawing.Size(568, 558);
            this.dgvPrestamos.TabIndex = 2;
            this.dgvPrestamos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPrestamos_CellFormatting);
            this.dgvPrestamos.SelectionChanged += new System.EventHandler(this.dgvPrestamos_SelectionChanged);
            // 
            // colLector
            // 
            this.colLector.FillWeight = 120F;
            this.colLector.HeaderText = "Lector";
            this.colLector.Name = "colLector";
            this.colLector.ReadOnly = true;
            // 
            // colLibro
            // 
            this.colLibro.FillWeight = 150F;
            this.colLibro.HeaderText = "Libro";
            this.colLibro.Name = "colLibro";
            this.colLibro.ReadOnly = true;
            // 
            // colEjemplar
            // 
            this.colEjemplar.FillWeight = 40F;
            this.colEjemplar.HeaderText = "Ej.";
            this.colEjemplar.Name = "colEjemplar";
            this.colEjemplar.ReadOnly = true;
            // 
            // colVence
            // 
            this.colVence.FillWeight = 80F;
            this.colVence.HeaderText = "Vence";
            this.colVence.Name = "colVence";
            this.colVence.ReadOnly = true;
            // 
            // colMora
            // 
            this.colMora.FillWeight = 60F;
            this.colMora.HeaderText = "Días de mora";
            this.colMora.Name = "colMora";
            this.colMora.ReadOnly = true;
            // 
            // pnlDetalle
            // 
            this.pnlDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDetalle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.pnlDetalle.Controls.Add(this.lblDetalle);
            this.pnlDetalle.Controls.Add(this.lblSeleccion);
            this.pnlDetalle.Controls.Add(this.lblEstadoTitulo);
            this.pnlDetalle.Controls.Add(this.rbBuenEstado);
            this.pnlDetalle.Controls.Add(this.rbMalEstado);
            this.pnlDetalle.Controls.Add(this.lblPuntosTitulo);
            this.pnlDetalle.Controls.Add(this.lblPuntos);
            this.pnlDetalle.Controls.Add(this.lblPuntosDetalle);
            this.pnlDetalle.Controls.Add(this.btnRegistrar);
            this.pnlDetalle.Location = new System.Drawing.Point(624, 24);
            this.pnlDetalle.Name = "pnlDetalle";
            this.pnlDetalle.Size = new System.Drawing.Size(368, 600);
            this.pnlDetalle.TabIndex = 3;
            // 
            // lblDetalle
            // 
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.BackColor = System.Drawing.Color.Transparent;
            this.lblDetalle.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblDetalle.Location = new System.Drawing.Point(18, 12);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(122, 23);
            this.lblDetalle.TabIndex = 0;
            this.lblDetalle.Text = "Devolución";
            // 
            // lblSeleccion
            // 
            this.lblSeleccion.AutoSize = true;
            this.lblSeleccion.BackColor = System.Drawing.Color.Transparent;
            this.lblSeleccion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSeleccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblSeleccion.Location = new System.Drawing.Point(20, 56);
            this.lblSeleccion.MaximumSize = new System.Drawing.Size(330, 0);
            this.lblSeleccion.Name = "lblSeleccion";
            this.lblSeleccion.Size = new System.Drawing.Size(217, 19);
            this.lblSeleccion.TabIndex = 1;
            this.lblSeleccion.Text = "Seleccioná un préstamo de la lista.";
            this.lblSeleccion.UseMnemonic = false;
            // 
            // lblEstadoTitulo
            // 
            this.lblEstadoTitulo.AutoSize = true;
            this.lblEstadoTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblEstadoTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstadoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblEstadoTitulo.Location = new System.Drawing.Point(20, 130);
            this.lblEstadoTitulo.Name = "lblEstadoTitulo";
            this.lblEstadoTitulo.Size = new System.Drawing.Size(115, 15);
            this.lblEstadoTitulo.TabIndex = 2;
            this.lblEstadoTitulo.Text = "Estado del ejemplar";
            // 
            // rbBuenEstado
            // 
            this.rbBuenEstado.AutoSize = true;
            this.rbBuenEstado.Checked = true;
            this.rbBuenEstado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbBuenEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.rbBuenEstado.Location = new System.Drawing.Point(22, 154);
            this.rbBuenEstado.Name = "rbBuenEstado";
            this.rbBuenEstado.Size = new System.Drawing.Size(103, 23);
            this.rbBuenEstado.TabIndex = 3;
            this.rbBuenEstado.TabStop = true;
            this.rbBuenEstado.Text = "Buen estado";
            this.rbBuenEstado.UseVisualStyleBackColor = true;
            this.rbBuenEstado.CheckedChanged += new System.EventHandler(this.Estado_CheckedChanged);
            // 
            // rbMalEstado
            // 
            this.rbMalEstado.AutoSize = true;
            this.rbMalEstado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbMalEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.rbMalEstado.Location = new System.Drawing.Point(22, 184);
            this.rbMalEstado.Name = "rbMalEstado";
            this.rbMalEstado.Size = new System.Drawing.Size(176, 23);
            this.rbMalEstado.TabIndex = 4;
            this.rbMalEstado.Text = "Mal estado (-10 puntos)";
            this.rbMalEstado.UseVisualStyleBackColor = true;
            this.rbMalEstado.CheckedChanged += new System.EventHandler(this.Estado_CheckedChanged);
            // 
            // lblPuntosTitulo
            // 
            this.lblPuntosTitulo.AutoSize = true;
            this.lblPuntosTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblPuntosTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPuntosTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblPuntosTitulo.Location = new System.Drawing.Point(20, 236);
            this.lblPuntosTitulo.Name = "lblPuntosTitulo";
            this.lblPuntosTitulo.Size = new System.Drawing.Size(45, 15);
            this.lblPuntosTitulo.TabIndex = 5;
            this.lblPuntosTitulo.Text = "Puntos";
            // 
            // lblPuntos
            // 
            this.lblPuntos.AutoSize = true;
            this.lblPuntos.BackColor = System.Drawing.Color.Transparent;
            this.lblPuntos.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblPuntos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblPuntos.Location = new System.Drawing.Point(18, 256);
            this.lblPuntos.Name = "lblPuntos";
            this.lblPuntos.Size = new System.Drawing.Size(24, 31);
            this.lblPuntos.TabIndex = 6;
            this.lblPuntos.Text = "-";
            // 
            // lblPuntosDetalle
            // 
            this.lblPuntosDetalle.AutoSize = true;
            this.lblPuntosDetalle.BackColor = System.Drawing.Color.Transparent;
            this.lblPuntosDetalle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPuntosDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblPuntosDetalle.Location = new System.Drawing.Point(20, 300);
            this.lblPuntosDetalle.MaximumSize = new System.Drawing.Size(330, 0);
            this.lblPuntosDetalle.Name = "lblPuntosDetalle";
            this.lblPuntosDetalle.Size = new System.Drawing.Size(0, 15);
            this.lblPuntosDetalle.TabIndex = 7;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(213)))), ((int)(((byte)(195)))));
            this.btnRegistrar.Location = new System.Drawing.Point(22, 526);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(323, 44);
            this.btnRegistrar.TabIndex = 5;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // FormDevolucion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(213)))), ((int)(((byte)(195)))));
            this.ClientSize = new System.Drawing.Size(1024, 656);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.dgvPrestamos);
            this.Controls.Add(this.pnlDetalle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.Name = "FormDevolucion";
            this.Text = "Devoluciones";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).EndInit();
            this.pnlDetalle.ResumeLayout(false);
            this.pnlDetalle.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvPrestamos;
        private System.Windows.Forms.Panel pnlDetalle;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.Label lblSeleccion;
        private System.Windows.Forms.Label lblEstadoTitulo;
        private System.Windows.Forms.RadioButton rbBuenEstado;
        private System.Windows.Forms.RadioButton rbMalEstado;
        private System.Windows.Forms.Label lblPuntosTitulo;
        private System.Windows.Forms.Label lblPuntos;
        private System.Windows.Forms.Label lblPuntosDetalle;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLector;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLibro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEjemplar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVence;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMora;
    }
}
