namespace Biblioteca.UI.Formularios
{
    partial class FormReporteVencimientos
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
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblLeyenda = new System.Windows.Forms.Label();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.dgvVencimientos = new System.Windows.Forms.DataGridView();
            this.colLector = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLibro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEjemplar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFechaPrestamo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasRestantes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVencimientos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblTotal.Location = new System.Drawing.Point(32, 28);
            this.lblTotal.Text = "0 préstamos";
            this.lblTotal.Name = "lblTotal";
            // 
            // lblLeyenda
            // 
            this.lblLeyenda.AutoSize = true;
            this.lblLeyenda.BackColor = System.Drawing.Color.Transparent;
            this.lblLeyenda.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLeyenda.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblLeyenda.Location = new System.Drawing.Point(200, 34);
            this.lblLeyenda.Text = "En rosa: vencen en 2 días hábiles o menos.";
            this.lblLeyenda.Name = "lblLeyenda";
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnActualizar.Location = new System.Drawing.Point(852, 23);
            this.btnActualizar.Size = new System.Drawing.Size(140, 32);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.TabIndex = 0;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // dgvVencimientos
            // 
            this.dgvVencimientos.AllowUserToAddRows = false;
            this.dgvVencimientos.AllowUserToDeleteRows = false;
            this.dgvVencimientos.AllowUserToResizeRows = false;
            this.dgvVencimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVencimientos.BackgroundColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.dgvVencimientos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVencimientos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLector,
            this.colEmail,
            this.colLibro,
            this.colEjemplar,
            this.colFechaPrestamo,
            this.colVence,
            this.colDiasRestantes});
            this.dgvVencimientos.Location = new System.Drawing.Point(32, 70);
            this.dgvVencimientos.MultiSelect = false;
            this.dgvVencimientos.ReadOnly = true;
            this.dgvVencimientos.RowHeadersVisible = false;
            this.dgvVencimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVencimientos.Size = new System.Drawing.Size(960, 554);
            this.dgvVencimientos.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvVencimientos.Name = "dgvVencimientos";
            this.dgvVencimientos.TabIndex = 1;
            this.dgvVencimientos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvVencimientos_CellFormatting);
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
            this.colLibro.FillWeight = 180F;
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
            // colFechaPrestamo
            // 
            this.colFechaPrestamo.FillWeight = 80F;
            this.colFechaPrestamo.HeaderText = "Prestado";
            this.colFechaPrestamo.Name = "colFechaPrestamo";
            this.colFechaPrestamo.ReadOnly = true;
            // 
            // colVence
            // 
            this.colVence.FillWeight = 80F;
            this.colVence.HeaderText = "Vence";
            this.colVence.Name = "colVence";
            this.colVence.ReadOnly = true;
            // 
            // colDiasRestantes
            // 
            this.colDiasRestantes.FillWeight = 70F;
            this.colDiasRestantes.HeaderText = "Días hábiles";
            this.colDiasRestantes.Name = "colDiasRestantes";
            this.colDiasRestantes.ReadOnly = true;
            // 
            // FormReporteVencimientos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.ClientSize = new System.Drawing.Size(1024, 656);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.Name = "FormReporteVencimientos";
            this.Text = "Próximos a vencer";
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblLeyenda);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.dgvVencimientos);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVencimientos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblLeyenda;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.DataGridView dgvVencimientos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLector;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLibro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEjemplar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFechaPrestamo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVence;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiasRestantes;
    }
}
