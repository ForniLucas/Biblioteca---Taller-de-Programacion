namespace Biblioteca.UI.Formularios
{
    partial class FormMensaje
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
            this.pnlBuho = new System.Windows.Forms.Panel();
            this.picBuho = new System.Windows.Forms.PictureBox();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTexto = new System.Windows.Forms.Label();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picBuho)).BeginInit();
            this.pnlBuho.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBuho
            //
            this.pnlBuho.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.pnlBuho.Controls.Add(this.picBuho);
            this.pnlBuho.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBuho.Location = new System.Drawing.Point(6, 1);
            this.pnlBuho.Name = "pnlBuho";
            this.pnlBuho.Padding = new System.Windows.Forms.Padding(14, 18, 14, 18);
            this.pnlBuho.Size = new System.Drawing.Size(160, 208);
            this.pnlBuho.TabIndex = 0;
            //
            // picBuho
            //
            this.picBuho.BackColor = System.Drawing.Color.Transparent;
            this.picBuho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picBuho.Location = new System.Drawing.Point(14, 18);
            this.picBuho.Name = "picBuho";
            this.picBuho.Size = new System.Drawing.Size(132, 172);
            this.picBuho.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBuho.TabIndex = 0;
            this.picBuho.TabStop = false;
            //
            // pnlContenido
            //
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.pnlContenido.Controls.Add(this.lblTitulo);
            this.pnlContenido.Controls.Add(this.lblTexto);
            this.pnlContenido.Controls.Add(this.btnAceptar);
            this.pnlContenido.Controls.Add(this.btnCancelar);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(166, 1);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Size = new System.Drawing.Size(393, 208);
            this.pnlContenido.TabIndex = 1;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblTitulo.Location = new System.Drawing.Point(22, 22);
            this.lblTitulo.MaximumSize = new System.Drawing.Size(348, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(66, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Título";
            //
            // lblTexto
            //
            this.lblTexto.AutoSize = true;
            this.lblTexto.BackColor = System.Drawing.Color.Transparent;
            this.lblTexto.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTexto.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblTexto.Location = new System.Drawing.Point(24, 58);
            this.lblTexto.MaximumSize = new System.Drawing.Size(346, 0);
            this.lblTexto.Name = "lblTexto";
            this.lblTexto.Size = new System.Drawing.Size(122, 19);
            this.lblTexto.TabIndex = 1;
            this.lblTexto.Text = "Texto del mensaje.";
            this.lblTexto.UseMnemonic = false;
            //
            // btnAceptar
            //
            this.btnAceptar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAceptar.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnAceptar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAceptar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnAceptar.FlatAppearance.BorderSize = 0;
            this.btnAceptar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAceptar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAceptar.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnAceptar.Location = new System.Drawing.Point(219, 148);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(152, 38);
            this.btnAceptar.TabIndex = 2;
            this.btnAceptar.Text = "ENTENDIDO";
            this.btnAceptar.UseVisualStyleBackColor = false;
            //
            // btnCancelar
            //
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnCancelar.FlatAppearance.BorderSize = 1;
            this.btnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 204, 204);
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnCancelar.Location = new System.Drawing.Point(99, 148);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(110, 38);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            //
            // FormMensaje
            //
            this.AcceptButton = this.btnAceptar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(560, 210);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlBuho);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormMensaje";
            this.Padding = new System.Windows.Forms.Padding(6, 1, 1, 1);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Biblioteca";
            ((System.ComponentModel.ISupportInitialize)(this.picBuho)).EndInit();
            this.pnlBuho.ResumeLayout(false);
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBuho;
        private System.Windows.Forms.PictureBox picBuho;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTexto;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
