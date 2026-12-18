namespace Biblioteca.UI.Formularios
{
    partial class FormPrestamo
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
            this.lblBuscarLector = new System.Windows.Forms.Label();
            this.txtBuscarLector = new System.Windows.Forms.TextBox();
            this.dgvLectores = new System.Windows.Forms.DataGridView();
            this.colLector = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDni = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPuntaje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblBuscarLibro = new System.Windows.Forms.Label();
            this.txtBuscarLibro = new System.Windows.Forms.TextBox();
            this.dgvLibros = new System.Windows.Forms.DataGridView();
            this.colTitulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAutor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDisponibles = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFicha = new System.Windows.Forms.Panel();
            this.pnlPapel = new System.Windows.Forms.Panel();
            this.lblFichaLector = new System.Windows.Forms.Label();
            this.lblLector = new System.Windows.Forms.Label();
            this.pnlRenglonLector = new System.Windows.Forms.Panel();
            this.lblLectorDatos = new System.Windows.Forms.Label();
            this.flpPrestamos = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFichaLibro = new System.Windows.Forms.Label();
            this.lblLibro = new System.Windows.Forms.Label();
            this.pnlRenglonLibro = new System.Windows.Forms.Panel();
            this.lblAutor = new System.Windows.Forms.Label();
            this.lblEjemplar = new System.Windows.Forms.Label();
            this.cboEjemplar = new System.Windows.Forms.ComboBox();
            this.lblFichaDias = new System.Windows.Forms.Label();
            this.nudDias = new System.Windows.Forms.NumericUpDown();
            this.lblDesdeHoy = new System.Windows.Forms.Label();
            this.lblPlazo = new System.Windows.Forms.Label();
            this.lblFichaVence = new System.Windows.Forms.Label();
            this.lblVence = new System.Windows.Forms.Label();
            this.btnPrestar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLectores)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).BeginInit();
            this.pnlFicha.SuspendLayout();
            this.pnlPapel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDias)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBuscarLector
            // 
            this.lblBuscarLector.AutoSize = true;
            this.lblBuscarLector.BackColor = System.Drawing.Color.Transparent;
            this.lblBuscarLector.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscarLector.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblBuscarLector.Location = new System.Drawing.Point(22, 18);
            this.lblBuscarLector.Name = "lblBuscarLector";
            this.lblBuscarLector.Size = new System.Drawing.Size(80, 15);
            this.lblBuscarLector.TabIndex = 0;
            this.lblBuscarLector.Text = "Buscar lector";
            // 
            // txtBuscarLector
            // 
            this.txtBuscarLector.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscarLector.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.txtBuscarLector.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscarLector.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscarLector.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.txtBuscarLector.Location = new System.Drawing.Point(24, 38);
            this.txtBuscarLector.Name = "txtBuscarLector";
            this.txtBuscarLector.Size = new System.Drawing.Size(592, 25);
            this.txtBuscarLector.TabIndex = 0;
            this.txtBuscarLector.TextChanged += new System.EventHandler(this.txtBuscarLector_TextChanged);
            // 
            // dgvLectores
            // 
            this.dgvLectores.AllowUserToAddRows = false;
            this.dgvLectores.AllowUserToDeleteRows = false;
            this.dgvLectores.AllowUserToResizeRows = false;
            this.dgvLectores.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLectores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLectores.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.dgvLectores.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLectores.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLector,
            this.colDni,
            this.colPuntaje});
            this.dgvLectores.Location = new System.Drawing.Point(24, 70);
            this.dgvLectores.MultiSelect = false;
            this.dgvLectores.Name = "dgvLectores";
            this.dgvLectores.ReadOnly = true;
            this.dgvLectores.RowHeadersVisible = false;
            this.dgvLectores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLectores.Size = new System.Drawing.Size(592, 198);
            this.dgvLectores.TabIndex = 1;
            this.dgvLectores.SelectionChanged += new System.EventHandler(this.dgvLectores_SelectionChanged);
            // 
            // colLector
            // 
            this.colLector.FillWeight = 200F;
            this.colLector.HeaderText = "Apellido y nombre";
            this.colLector.Name = "colLector";
            this.colLector.ReadOnly = true;
            // 
            // colDni
            // 
            this.colDni.FillWeight = 90F;
            this.colDni.HeaderText = "DNI";
            this.colDni.MinimumWidth = 90;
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
            // lblBuscarLibro
            // 
            this.lblBuscarLibro.AutoSize = true;
            this.lblBuscarLibro.BackColor = System.Drawing.Color.Transparent;
            this.lblBuscarLibro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscarLibro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblBuscarLibro.Location = new System.Drawing.Point(22, 288);
            this.lblBuscarLibro.Name = "lblBuscarLibro";
            this.lblBuscarLibro.Size = new System.Drawing.Size(72, 15);
            this.lblBuscarLibro.TabIndex = 2;
            this.lblBuscarLibro.Text = "Buscar libro";
            // 
            // txtBuscarLibro
            // 
            this.txtBuscarLibro.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscarLibro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.txtBuscarLibro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscarLibro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscarLibro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.txtBuscarLibro.Location = new System.Drawing.Point(24, 308);
            this.txtBuscarLibro.Name = "txtBuscarLibro";
            this.txtBuscarLibro.Size = new System.Drawing.Size(592, 25);
            this.txtBuscarLibro.TabIndex = 2;
            this.txtBuscarLibro.TextChanged += new System.EventHandler(this.txtBuscarLibro_TextChanged);
            // 
            // dgvLibros
            // 
            this.dgvLibros.AllowUserToAddRows = false;
            this.dgvLibros.AllowUserToDeleteRows = false;
            this.dgvLibros.AllowUserToResizeRows = false;
            this.dgvLibros.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLibros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLibros.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.dgvLibros.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLibros.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTitulo,
            this.colAutor,
            this.colDisponibles});
            this.dgvLibros.Location = new System.Drawing.Point(24, 340);
            this.dgvLibros.MultiSelect = false;
            this.dgvLibros.Name = "dgvLibros";
            this.dgvLibros.ReadOnly = true;
            this.dgvLibros.RowHeadersVisible = false;
            this.dgvLibros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLibros.Size = new System.Drawing.Size(592, 292);
            this.dgvLibros.TabIndex = 3;
            this.dgvLibros.SelectionChanged += new System.EventHandler(this.dgvLibros_SelectionChanged);
            // 
            // colTitulo
            // 
            this.colTitulo.FillWeight = 200F;
            this.colTitulo.HeaderText = "Título";
            this.colTitulo.Name = "colTitulo";
            this.colTitulo.ReadOnly = true;
            // 
            // colAutor
            // 
            this.colAutor.FillWeight = 150F;
            this.colAutor.HeaderText = "Autor";
            this.colAutor.Name = "colAutor";
            this.colAutor.ReadOnly = true;
            // 
            // colDisponibles
            // 
            this.colDisponibles.FillWeight = 80F;
            this.colDisponibles.HeaderText = "Disponibles";
            this.colDisponibles.MinimumWidth = 105;
            this.colDisponibles.Name = "colDisponibles";
            this.colDisponibles.ReadOnly = true;
            // 
            // pnlFicha
            // 
            this.pnlFicha.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFicha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlFicha.Controls.Add(this.pnlPapel);
            this.pnlFicha.Location = new System.Drawing.Point(640, 20);
            this.pnlFicha.Name = "pnlFicha";
            this.pnlFicha.Padding = new System.Windows.Forms.Padding(6, 1, 1, 1);
            this.pnlFicha.Size = new System.Drawing.Size(360, 612);
            this.pnlFicha.TabIndex = 4;
            // 
            // pnlPapel
            // 
            this.pnlPapel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.pnlPapel.Controls.Add(this.lblFichaLector);
            this.pnlPapel.Controls.Add(this.lblLector);
            this.pnlPapel.Controls.Add(this.pnlRenglonLector);
            this.pnlPapel.Controls.Add(this.lblLectorDatos);
            this.pnlPapel.Controls.Add(this.flpPrestamos);
            this.pnlPapel.Controls.Add(this.lblFichaLibro);
            this.pnlPapel.Controls.Add(this.lblLibro);
            this.pnlPapel.Controls.Add(this.pnlRenglonLibro);
            this.pnlPapel.Controls.Add(this.lblAutor);
            this.pnlPapel.Controls.Add(this.lblEjemplar);
            this.pnlPapel.Controls.Add(this.cboEjemplar);
            this.pnlPapel.Controls.Add(this.lblFichaDias);
            this.pnlPapel.Controls.Add(this.nudDias);
            this.pnlPapel.Controls.Add(this.lblDesdeHoy);
            this.pnlPapel.Controls.Add(this.lblPlazo);
            this.pnlPapel.Controls.Add(this.lblFichaVence);
            this.pnlPapel.Controls.Add(this.lblVence);
            this.pnlPapel.Controls.Add(this.btnPrestar);
            this.pnlPapel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPapel.Location = new System.Drawing.Point(6, 1);
            this.pnlPapel.Name = "pnlPapel";
            this.pnlPapel.Size = new System.Drawing.Size(353, 610);
            this.pnlPapel.TabIndex = 0;
            // 
            // lblFichaLector
            // 
            this.lblFichaLector.AutoSize = true;
            this.lblFichaLector.BackColor = System.Drawing.Color.Transparent;
            this.lblFichaLector.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFichaLector.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFichaLector.Location = new System.Drawing.Point(20, 18);
            this.lblFichaLector.Name = "lblFichaLector";
            this.lblFichaLector.Size = new System.Drawing.Size(43, 15);
            this.lblFichaLector.TabIndex = 0;
            this.lblFichaLector.Text = "Lector";
            // 
            // lblLector
            // 
            this.lblLector.AutoEllipsis = true;
            this.lblLector.BackColor = System.Drawing.Color.Transparent;
            this.lblLector.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblLector.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblLector.Location = new System.Drawing.Point(18, 38);
            this.lblLector.Name = "lblLector";
            this.lblLector.Size = new System.Drawing.Size(313, 28);
            this.lblLector.TabIndex = 1;
            // 
            // pnlRenglonLector
            // 
            this.pnlRenglonLector.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(167)))), ((int)(((byte)(148)))));
            this.pnlRenglonLector.Location = new System.Drawing.Point(22, 67);
            this.pnlRenglonLector.Name = "pnlRenglonLector";
            this.pnlRenglonLector.Size = new System.Drawing.Size(309, 1);
            this.pnlRenglonLector.TabIndex = 2;
            // 
            // lblLectorDatos
            // 
            this.lblLectorDatos.AutoSize = true;
            this.lblLectorDatos.BackColor = System.Drawing.Color.Transparent;
            this.lblLectorDatos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLectorDatos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblLectorDatos.Location = new System.Drawing.Point(20, 73);
            this.lblLectorDatos.Name = "lblLectorDatos";
            this.lblLectorDatos.Size = new System.Drawing.Size(0, 15);
            this.lblLectorDatos.TabIndex = 3;
            // 
            // flpPrestamos
            // 
            this.flpPrestamos.BackColor = System.Drawing.Color.Transparent;
            this.flpPrestamos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpPrestamos.Location = new System.Drawing.Point(20, 94);
            this.flpPrestamos.Name = "flpPrestamos";
            this.flpPrestamos.Size = new System.Drawing.Size(311, 72);
            this.flpPrestamos.TabIndex = 4;
            this.flpPrestamos.WrapContents = false;
            // 
            // lblFichaLibro
            // 
            this.lblFichaLibro.AutoSize = true;
            this.lblFichaLibro.BackColor = System.Drawing.Color.Transparent;
            this.lblFichaLibro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFichaLibro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFichaLibro.Location = new System.Drawing.Point(20, 178);
            this.lblFichaLibro.Name = "lblFichaLibro";
            this.lblFichaLibro.Size = new System.Drawing.Size(35, 15);
            this.lblFichaLibro.TabIndex = 5;
            this.lblFichaLibro.Text = "Libro";
            // 
            // lblLibro
            // 
            this.lblLibro.AutoEllipsis = true;
            this.lblLibro.BackColor = System.Drawing.Color.Transparent;
            this.lblLibro.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblLibro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblLibro.Location = new System.Drawing.Point(18, 198);
            this.lblLibro.Name = "lblLibro";
            this.lblLibro.Size = new System.Drawing.Size(313, 28);
            this.lblLibro.TabIndex = 6;
            this.lblLibro.UseMnemonic = false;
            // 
            // pnlRenglonLibro
            // 
            this.pnlRenglonLibro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(167)))), ((int)(((byte)(148)))));
            this.pnlRenglonLibro.Location = new System.Drawing.Point(22, 227);
            this.pnlRenglonLibro.Name = "pnlRenglonLibro";
            this.pnlRenglonLibro.Size = new System.Drawing.Size(309, 1);
            this.pnlRenglonLibro.TabIndex = 7;
            // 
            // lblAutor
            // 
            this.lblAutor.AutoEllipsis = true;
            this.lblAutor.BackColor = System.Drawing.Color.Transparent;
            this.lblAutor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAutor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblAutor.Location = new System.Drawing.Point(20, 233);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(311, 18);
            this.lblAutor.TabIndex = 8;
            this.lblAutor.UseMnemonic = false;
            // 
            // lblEjemplar
            // 
            this.lblEjemplar.AutoSize = true;
            this.lblEjemplar.BackColor = System.Drawing.Color.Transparent;
            this.lblEjemplar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEjemplar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblEjemplar.Location = new System.Drawing.Point(20, 262);
            this.lblEjemplar.Name = "lblEjemplar";
            this.lblEjemplar.Size = new System.Drawing.Size(73, 15);
            this.lblEjemplar.TabIndex = 9;
            this.lblEjemplar.Text = "Ejemplar N.º";
            // 
            // cboEjemplar
            // 
            this.cboEjemplar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.cboEjemplar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEjemplar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboEjemplar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboEjemplar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.cboEjemplar.FormattingEnabled = true;
            this.cboEjemplar.Location = new System.Drawing.Point(104, 258);
            this.cboEjemplar.Name = "cboEjemplar";
            this.cboEjemplar.Size = new System.Drawing.Size(80, 25);
            this.cboEjemplar.TabIndex = 0;
            // 
            // lblFichaDias
            // 
            this.lblFichaDias.AutoSize = true;
            this.lblFichaDias.BackColor = System.Drawing.Color.Transparent;
            this.lblFichaDias.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFichaDias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFichaDias.Location = new System.Drawing.Point(20, 312);
            this.lblFichaDias.Name = "lblFichaDias";
            this.lblFichaDias.Size = new System.Drawing.Size(71, 15);
            this.lblFichaDias.TabIndex = 10;
            this.lblFichaDias.Text = "Días hábiles";
            // 
            // nudDias
            // 
            this.nudDias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.nudDias.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudDias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.nudDias.Location = new System.Drawing.Point(22, 332);
            this.nudDias.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudDias.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudDias.Name = "nudDias";
            this.nudDias.Size = new System.Drawing.Size(64, 25);
            this.nudDias.TabIndex = 1;
            this.nudDias.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudDias.ValueChanged += new System.EventHandler(this.nudDias_ValueChanged);
            // 
            // lblDesdeHoy
            // 
            this.lblDesdeHoy.AutoSize = true;
            this.lblDesdeHoy.BackColor = System.Drawing.Color.Transparent;
            this.lblDesdeHoy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDesdeHoy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblDesdeHoy.Location = new System.Drawing.Point(94, 336);
            this.lblDesdeHoy.Name = "lblDesdeHoy";
            this.lblDesdeHoy.Size = new System.Drawing.Size(0, 15);
            this.lblDesdeHoy.TabIndex = 11;
            // 
            // lblPlazo
            // 
            this.lblPlazo.AutoSize = true;
            this.lblPlazo.BackColor = System.Drawing.Color.Transparent;
            this.lblPlazo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlazo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.lblPlazo.Location = new System.Drawing.Point(20, 364);
            this.lblPlazo.MaximumSize = new System.Drawing.Size(311, 0);
            this.lblPlazo.Name = "lblPlazo";
            this.lblPlazo.Size = new System.Drawing.Size(0, 15);
            this.lblPlazo.TabIndex = 12;
            // 
            // lblFichaVence
            // 
            this.lblFichaVence.AutoSize = true;
            this.lblFichaVence.BackColor = System.Drawing.Color.Transparent;
            this.lblFichaVence.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFichaVence.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblFichaVence.Location = new System.Drawing.Point(20, 410);
            this.lblFichaVence.Name = "lblFichaVence";
            this.lblFichaVence.Size = new System.Drawing.Size(54, 15);
            this.lblFichaVence.TabIndex = 13;
            this.lblFichaVence.Text = "Vence el";
            // 
            // lblVence
            // 
            this.lblVence.AutoSize = true;
            this.lblVence.BackColor = System.Drawing.Color.Transparent;
            this.lblVence.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblVence.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblVence.Location = new System.Drawing.Point(17, 428);
            this.lblVence.Name = "lblVence";
            this.lblVence.Size = new System.Drawing.Size(0, 31);
            this.lblVence.TabIndex = 14;
            // 
            // btnPrestar
            // 
            this.btnPrestar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrestar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPrestar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrestar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPrestar.FlatAppearance.BorderSize = 0;
            this.btnPrestar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPrestar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrestar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrestar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(213)))), ((int)(((byte)(195)))));
            this.btnPrestar.Location = new System.Drawing.Point(22, 544);
            this.btnPrestar.Name = "btnPrestar";
            this.btnPrestar.Size = new System.Drawing.Size(309, 44);
            this.btnPrestar.TabIndex = 2;
            this.btnPrestar.Text = "Prestar";
            this.btnPrestar.UseVisualStyleBackColor = false;
            this.btnPrestar.Click += new System.EventHandler(this.btnPrestar_Click);
            // 
            // FormPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(213)))), ((int)(((byte)(195)))));
            this.ClientSize = new System.Drawing.Size(1024, 656);
            this.Controls.Add(this.lblBuscarLector);
            this.Controls.Add(this.txtBuscarLector);
            this.Controls.Add(this.dgvLectores);
            this.Controls.Add(this.lblBuscarLibro);
            this.Controls.Add(this.txtBuscarLibro);
            this.Controls.Add(this.dgvLibros);
            this.Controls.Add(this.pnlFicha);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.Name = "FormPrestamo";
            this.Text = "Nuevo préstamo";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLectores)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).EndInit();
            this.pnlFicha.ResumeLayout(false);
            this.pnlPapel.ResumeLayout(false);
            this.pnlPapel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBuscarLector;
        private System.Windows.Forms.TextBox txtBuscarLector;
        private System.Windows.Forms.DataGridView dgvLectores;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLector;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPuntaje;
        private System.Windows.Forms.Label lblBuscarLibro;
        private System.Windows.Forms.TextBox txtBuscarLibro;
        private System.Windows.Forms.DataGridView dgvLibros;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAutor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDisponibles;
        private System.Windows.Forms.Panel pnlFicha;
        private System.Windows.Forms.Panel pnlPapel;
        private System.Windows.Forms.Label lblFichaLector;
        private System.Windows.Forms.Label lblLector;
        private System.Windows.Forms.Panel pnlRenglonLector;
        private System.Windows.Forms.Label lblLectorDatos;
        private System.Windows.Forms.FlowLayoutPanel flpPrestamos;
        private System.Windows.Forms.Label lblFichaLibro;
        private System.Windows.Forms.Label lblLibro;
        private System.Windows.Forms.Panel pnlRenglonLibro;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.Label lblEjemplar;
        private System.Windows.Forms.ComboBox cboEjemplar;
        private System.Windows.Forms.Label lblFichaDias;
        private System.Windows.Forms.NumericUpDown nudDias;
        private System.Windows.Forms.Label lblDesdeHoy;
        private System.Windows.Forms.Label lblPlazo;
        private System.Windows.Forms.Label lblFichaVence;
        private System.Windows.Forms.Label lblVence;
        private System.Windows.Forms.Button btnPrestar;
    }
}
