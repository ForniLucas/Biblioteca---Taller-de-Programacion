namespace Biblioteca.UI.Formularios
{
    partial class FichaLibro
    {
        /// <summary>Variable del diseñador necesaria.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Limpia los recursos que se estén usando.</summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpFicha = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblAutor = new System.Windows.Forms.Label();
            this.pnlRenglon = new System.Windows.Forms.Panel();
            this.pnlPortada = new System.Windows.Forms.Panel();
            this.lblBuscando = new System.Windows.Forms.Label();
            this.picPortada = new System.Windows.Forms.PictureBox();
            this.lblEditorial = new System.Windows.Forms.Label();
            this.lblIsbn = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picPortada)).BeginInit();
            this.tlpFicha.SuspendLayout();
            this.pnlPortada.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpFicha
            //
            this.tlpFicha.BackColor = System.Drawing.Color.Transparent;
            this.tlpFicha.ColumnCount = 1;
            this.tlpFicha.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFicha.Controls.Add(this.lblTitulo, 0, 0);
            this.tlpFicha.Controls.Add(this.lblAutor, 0, 1);
            this.tlpFicha.Controls.Add(this.pnlRenglon, 0, 2);
            this.tlpFicha.Controls.Add(this.pnlPortada, 0, 3);
            this.tlpFicha.Controls.Add(this.lblEditorial, 0, 4);
            this.tlpFicha.Controls.Add(this.lblIsbn, 0, 5);
            this.tlpFicha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFicha.Location = new System.Drawing.Point(0, 0);
            this.tlpFicha.Name = "tlpFicha";
            this.tlpFicha.Padding = new System.Windows.Forms.Padding(18, 18, 18, 0);
            this.tlpFicha.RowCount = 6;
            this.tlpFicha.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFicha.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFicha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.tlpFicha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFicha.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFicha.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFicha.Size = new System.Drawing.Size(353, 544);
            this.tlpFicha.TabIndex = 0;
            //
            // lblTitulo
            //
            this.lblTitulo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblTitulo.Location = new System.Drawing.Point(18, 18);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(317, 23);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.UseMnemonic = false;
            //
            // lblAutor
            //
            this.lblAutor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAutor.AutoSize = true;
            this.lblAutor.BackColor = System.Drawing.Color.Transparent;
            this.lblAutor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAutor.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblAutor.Location = new System.Drawing.Point(20, 43);
            this.lblAutor.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(313, 19);
            this.lblAutor.TabIndex = 1;
            this.lblAutor.UseMnemonic = false;
            //
            // pnlRenglon
            //
            this.pnlRenglon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRenglon.BackColor = System.Drawing.Color.FromArgb(180, 167, 148);
            this.pnlRenglon.Location = new System.Drawing.Point(22, 70);
            this.pnlRenglon.Margin = new System.Windows.Forms.Padding(4, 8, 4, 12);
            this.pnlRenglon.Name = "pnlRenglon";
            this.pnlRenglon.Size = new System.Drawing.Size(309, 1);
            this.pnlRenglon.TabIndex = 2;
            //
            // pnlPortada
            //
            this.pnlPortada.BackColor = System.Drawing.Color.Transparent;
            this.pnlPortada.Controls.Add(this.lblBuscando);
            this.pnlPortada.Controls.Add(this.picPortada);
            this.pnlPortada.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPortada.Location = new System.Drawing.Point(22, 83);
            this.pnlPortada.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.pnlPortada.Name = "pnlPortada";
            this.pnlPortada.Size = new System.Drawing.Size(309, 417);
            this.pnlPortada.TabIndex = 3;
            //
            // lblBuscando
            //
            this.lblBuscando.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.lblBuscando.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBuscando.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBuscando.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblBuscando.Location = new System.Drawing.Point(0, 0);
            this.lblBuscando.Name = "lblBuscando";
            this.lblBuscando.Size = new System.Drawing.Size(309, 417);
            this.lblBuscando.TabIndex = 0;
            this.lblBuscando.Text = "Buscando la portada…";
            this.lblBuscando.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBuscando.Visible = false;
            //
            // picPortada
            //
            this.picPortada.BackColor = System.Drawing.Color.Transparent;
            this.picPortada.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPortada.Location = new System.Drawing.Point(0, 0);
            this.picPortada.Name = "picPortada";
            this.picPortada.Size = new System.Drawing.Size(309, 417);
            this.picPortada.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPortada.TabIndex = 1;
            this.picPortada.TabStop = false;
            //
            // lblEditorial
            //
            this.lblEditorial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEditorial.AutoSize = true;
            this.lblEditorial.BackColor = System.Drawing.Color.Transparent;
            this.lblEditorial.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEditorial.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblEditorial.Location = new System.Drawing.Point(20, 512);
            this.lblEditorial.Margin = new System.Windows.Forms.Padding(2, 12, 2, 0);
            this.lblEditorial.Name = "lblEditorial";
            this.lblEditorial.Size = new System.Drawing.Size(313, 15);
            this.lblEditorial.TabIndex = 4;
            this.lblEditorial.UseMnemonic = false;
            //
            // lblIsbn
            //
            this.lblIsbn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIsbn.AutoSize = true;
            this.lblIsbn.BackColor = System.Drawing.Color.Transparent;
            this.lblIsbn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIsbn.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblIsbn.Location = new System.Drawing.Point(20, 529);
            this.lblIsbn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.lblIsbn.Name = "lblIsbn";
            this.lblIsbn.Size = new System.Drawing.Size(313, 15);
            this.lblIsbn.TabIndex = 5;
            //
            // FichaLibro
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.Controls.Add(this.tlpFicha);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.Name = "FichaLibro";
            this.Size = new System.Drawing.Size(353, 544);
            ((System.ComponentModel.ISupportInitialize)(this.picPortada)).EndInit();
            this.pnlPortada.ResumeLayout(false);
            this.tlpFicha.ResumeLayout(false);
            this.tlpFicha.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFicha;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.Panel pnlRenglon;
        private System.Windows.Forms.Panel pnlPortada;
        private System.Windows.Forms.Label lblBuscando;
        private System.Windows.Forms.PictureBox picPortada;
        private System.Windows.Forms.Label lblEditorial;
        private System.Windows.Forms.Label lblIsbn;
    }
}