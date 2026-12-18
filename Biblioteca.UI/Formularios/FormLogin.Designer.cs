namespace Biblioteca.UI.Formularios
{
    partial class FormLogin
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
            this.pnlMarca = new System.Windows.Forms.Panel();
            this.picBuho = new System.Windows.Forms.PictureBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblLema = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblIndicacion = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblContrasena = new System.Windows.Forms.Label();
            this.txtContrasena = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picBuho)).BeginInit();
            this.pnlMarca.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMarca
            // 
            this.pnlMarca.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.pnlMarca.Location = new System.Drawing.Point(0, 0);
            this.pnlMarca.Size = new System.Drawing.Size(380, 520);
            this.pnlMarca.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMarca.Controls.Add(this.picBuho);
            this.pnlMarca.Controls.Add(this.lblMarca);
            this.pnlMarca.Controls.Add(this.lblLema);
            this.pnlMarca.Name = "pnlMarca";
            // 
            // picBuho
            // 
            this.picBuho.BackColor = System.Drawing.Color.Transparent;
            this.picBuho.Location = new System.Drawing.Point(90, 70);
            this.picBuho.Size = new System.Drawing.Size(200, 220);
            this.picBuho.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBuho.TabStop = false;
            this.picBuho.Name = "picBuho";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = false;
            this.lblMarca.BackColor = System.Drawing.Color.Transparent;
            this.lblMarca.Font = new System.Drawing.Font("Georgia", 30F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.lblMarca.Location = new System.Drawing.Point(0, 310);
            this.lblMarca.Text = "Biblioteca";
            this.lblMarca.Size = new System.Drawing.Size(380, 52);
            this.lblMarca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMarca.Name = "lblMarca";
            // 
            // lblLema
            // 
            this.lblLema.AutoSize = false;
            this.lblLema.BackColor = System.Drawing.Color.Transparent;
            this.lblLema.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblLema.ForeColor = System.Drawing.Color.FromArgb(244, 204, 204);
            this.lblLema.Location = new System.Drawing.Point(0, 366);
            this.lblLema.Text = "Gestión de préstamos";
            this.lblLema.Size = new System.Drawing.Size(380, 28);
            this.lblLema.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLema.Name = "lblLema";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblTitulo.Location = new System.Drawing.Point(440, 90);
            this.lblTitulo.Text = "Iniciar sesión";
            this.lblTitulo.Name = "lblTitulo";
            // 
            // lblIndicacion
            // 
            this.lblIndicacion.AutoSize = true;
            this.lblIndicacion.BackColor = System.Drawing.Color.Transparent;
            this.lblIndicacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIndicacion.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.lblIndicacion.Location = new System.Drawing.Point(443, 138);
            this.lblIndicacion.Text = "Ingresá con tu usuario administrador.";
            this.lblIndicacion.Name = "lblIndicacion";
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.BackColor = System.Drawing.Color.Transparent;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblUsuario.Location = new System.Drawing.Point(443, 190);
            this.lblUsuario.Text = "Usuario";
            this.lblUsuario.Name = "lblUsuario";
            // 
            // txtUsuario
            // 
            this.txtUsuario.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsuario.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.txtUsuario.Location = new System.Drawing.Point(443, 210);
            this.txtUsuario.Size = new System.Drawing.Size(360, 27);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.TabIndex = 0;
            // 
            // lblContrasena
            // 
            this.lblContrasena.AutoSize = true;
            this.lblContrasena.BackColor = System.Drawing.Color.Transparent;
            this.lblContrasena.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContrasena.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.lblContrasena.Location = new System.Drawing.Point(443, 260);
            this.lblContrasena.Text = "Contraseña";
            this.lblContrasena.Name = "lblContrasena";
            // 
            // txtContrasena
            // 
            this.txtContrasena.BackColor = System.Drawing.Color.FromArgb(245, 239, 230);
            this.txtContrasena.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContrasena.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContrasena.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.txtContrasena.Location = new System.Drawing.Point(443, 280);
            this.txtContrasena.Size = new System.Drawing.Size(360, 27);
            this.txtContrasena.UseSystemPasswordChar = true;
            this.txtContrasena.Name = "txtContrasena";
            this.txtContrasena.TabIndex = 1;
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(204, 0, 0);
            this.lblError.Location = new System.Drawing.Point(443, 322);
            this.lblError.Text = "Usuario o contraseña incorrectos.";
            this.lblError.Visible = false;
            this.lblError.Name = "lblError";
            // 
            // btnIngresar
            // 
            this.btnIngresar.BackColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnIngresar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIngresar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnIngresar.FlatAppearance.BorderSize = 0;
            this.btnIngresar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(102, 0, 0);
            this.btnIngresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIngresar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIngresar.ForeColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnIngresar.Location = new System.Drawing.Point(443, 352);
            this.btnIngresar.Size = new System.Drawing.Size(360, 44);
            this.btnIngresar.Text = "INGRESAR";
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.TabIndex = 2;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnSalir.FlatAppearance.BorderSize = 1;
            this.btnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 204, 204);
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.FromArgb(137, 0, 0);
            this.btnSalir.Location = new System.Drawing.Point(443, 406);
            this.btnSalir.Size = new System.Drawing.Size(360, 36);
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(226, 213, 195);
            this.ClientSize = new System.Drawing.Size(860, 520);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(89, 89, 89);
            this.Name = "FormLogin";
            this.Text = "Biblioteca - Iniciar sesión";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.AcceptButton = this.btnIngresar;
            this.Controls.Add(this.pnlMarca);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblIndicacion);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.lblContrasena);
            this.Controls.Add(this.txtContrasena);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.btnSalir);
            ((System.ComponentModel.ISupportInitialize)(this.picBuho)).EndInit();
            this.pnlMarca.ResumeLayout(false);
            this.pnlMarca.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlMarca;
        private System.Windows.Forms.PictureBox picBuho;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblLema;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblIndicacion;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblContrasena;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Button btnSalir;
    }
}
