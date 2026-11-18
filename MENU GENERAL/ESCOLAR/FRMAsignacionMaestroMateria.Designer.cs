namespace MENU_GENERAL.ESCOLAR
{
    partial class FRMAsignacionMaestroMateria
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRMAsignacionMaestroMateria));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.textBoxIdAsignacion = new System.Windows.Forms.TextBox();
            this.textBoxGrupo = new System.Windows.Forms.TextBox();
            this.textBoxSalon = new System.Windows.Forms.TextBox();
            this.textBoxDescripcion = new System.Windows.Forms.TextBox();
            this.textBoxObservaciones = new System.Windows.Forms.TextBox();
            this.cmbMaestros = new System.Windows.Forms.ComboBox();
            this.cmbMaterias = new System.Windows.Forms.ComboBox();
            this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.operacionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registrarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.savebtn = new System.Windows.Forms.ToolStripButton();
            this.nuevoBtn = new System.Windows.Forms.ToolStripButton();
            this.registrarbtn = new System.Windows.Forms.ToolStripButton();
            this.borrarbtn = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.sqlConnection1 = new System.Data.SqlClient.SqlConnection();
            this.labelListaAsignaciones = new System.Windows.Forms.Label();
            this.dgvAsignaciones = new System.Windows.Forms.DataGridView();
            this.idAsignacionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maestroColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.materiaColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grupoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salonColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fechaInicioColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fechaFinColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsignaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID Asignación";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Maestro";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Materia";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Grupo";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(320, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Salón";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 190);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Fecha Inicio";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(320, 190);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "Fecha Fin";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(13, 220);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(79, 16);
            this.label10.TabIndex = 9;
            this.label10.Text = "Descripción";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(13, 280);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(99, 16);
            this.label12.TabIndex = 11;
            this.label12.Text = "Observaciones";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(580, 194);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(151, 16);
            this.label13.TabIndex = 12;
            this.label13.Text = "(Marque si hay fecha fin)";
            // 
            // textBoxIdAsignacion
            // 
            this.textBoxIdAsignacion.Location = new System.Drawing.Point(140, 70);
            this.textBoxIdAsignacion.Name = "textBoxIdAsignacion";
            this.textBoxIdAsignacion.ReadOnly = true;
            this.textBoxIdAsignacion.Size = new System.Drawing.Size(120, 22);
            this.textBoxIdAsignacion.TabIndex = 13;
            // 
            // textBoxGrupo
            // 
            this.textBoxGrupo.Location = new System.Drawing.Point(140, 160);
            this.textBoxGrupo.Name = "textBoxGrupo";
            this.textBoxGrupo.Size = new System.Drawing.Size(150, 22);
            this.textBoxGrupo.TabIndex = 14;
            // 
            // textBoxSalon
            // 
            this.textBoxSalon.Location = new System.Drawing.Point(414, 160);
            this.textBoxSalon.Name = "textBoxSalon";
            this.textBoxSalon.Size = new System.Drawing.Size(150, 22);
            this.textBoxSalon.TabIndex = 15;
            // 
            // textBoxDescripcion
            // 
            this.textBoxDescripcion.Location = new System.Drawing.Point(140, 220);
            this.textBoxDescripcion.Multiline = true;
            this.textBoxDescripcion.Name = "textBoxDescripcion";
            this.textBoxDescripcion.Size = new System.Drawing.Size(780, 50);
            this.textBoxDescripcion.TabIndex = 16;
            // 
            // textBoxObservaciones
            // 
            this.textBoxObservaciones.Location = new System.Drawing.Point(140, 280);
            this.textBoxObservaciones.Multiline = true;
            this.textBoxObservaciones.Name = "textBoxObservaciones";
            this.textBoxObservaciones.Size = new System.Drawing.Size(780, 50);
            this.textBoxObservaciones.TabIndex = 18;
            // 
            // cmbMaestros
            // 
            this.cmbMaestros.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaestros.FormattingEnabled = true;
            this.cmbMaestros.Location = new System.Drawing.Point(140, 100);
            this.cmbMaestros.Name = "cmbMaestros";
            this.cmbMaestros.Size = new System.Drawing.Size(780, 24);
            this.cmbMaestros.TabIndex = 19;
            // 
            // cmbMaterias
            // 
            this.cmbMaterias.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaterias.FormattingEnabled = true;
            this.cmbMaterias.Location = new System.Drawing.Point(140, 130);
            this.cmbMaterias.Name = "cmbMaterias";
            this.cmbMaterias.Size = new System.Drawing.Size(780, 24);
            this.cmbMaterias.TabIndex = 20;
            // 
            // dtpFechaInicio
            // 
            this.dtpFechaInicio.Location = new System.Drawing.Point(140, 190);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new System.Drawing.Size(150, 22);
            this.dtpFechaInicio.TabIndex = 23;
            // 
            // dtpFechaFin
            // 
            this.dtpFechaFin.Checked = false;
            this.dtpFechaFin.Location = new System.Drawing.Point(414, 192);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.ShowCheckBox = true;
            this.dtpFechaFin.Size = new System.Drawing.Size(150, 22);
            this.dtpFechaFin.TabIndex = 24;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.operacionesToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1000, 28);
            this.menuStrip1.TabIndex = 25;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // operacionesToolStripMenuItem
            // 
            this.operacionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.registrarToolStripMenuItem,
            this.consultarToolStripMenuItem,
            this.eliminarToolStripMenuItem});
            this.operacionesToolStripMenuItem.Name = "operacionesToolStripMenuItem";
            this.operacionesToolStripMenuItem.Size = new System.Drawing.Size(106, 24);
            this.operacionesToolStripMenuItem.Text = "Operaciones";
            // 
            // registrarToolStripMenuItem
            // 
            this.registrarToolStripMenuItem.Name = "registrarToolStripMenuItem";
            this.registrarToolStripMenuItem.Size = new System.Drawing.Size(154, 26);
            this.registrarToolStripMenuItem.Text = "Registrar";
            // 
            // consultarToolStripMenuItem
            // 
            this.consultarToolStripMenuItem.Name = "consultarToolStripMenuItem";
            this.consultarToolStripMenuItem.Size = new System.Drawing.Size(154, 26);
            this.consultarToolStripMenuItem.Text = "Consultar";
            // 
            // eliminarToolStripMenuItem
            // 
            this.eliminarToolStripMenuItem.Name = "eliminarToolStripMenuItem";
            this.eliminarToolStripMenuItem.Size = new System.Drawing.Size(154, 26);
            this.eliminarToolStripMenuItem.Text = "Eliminar";
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(52, 24);
            this.salirToolStripMenuItem.Text = "Salir";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.savebtn,
            this.nuevoBtn,
            this.registrarbtn,
            this.borrarbtn});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1000, 27);
            this.toolStrip1.TabIndex = 26;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // savebtn
            // 
            this.savebtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.savebtn.Image = ((System.Drawing.Image)(resources.GetObject("savebtn.Image")));
            this.savebtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(29, 24);
            this.savebtn.Text = "Guardar";
            this.savebtn.ToolTipText = "Guardar";
            this.savebtn.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // nuevoBtn
            // 
            this.nuevoBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.nuevoBtn.Name = "nuevoBtn";
            this.nuevoBtn.Size = new System.Drawing.Size(56, 24);
            this.nuevoBtn.Text = "Nuevo";
            this.nuevoBtn.ToolTipText = "Iniciar una nueva asignación";
            this.nuevoBtn.Click += new System.EventHandler(this.nuevoBtn_Click);
            // 
            // registrarbtn
            // 
            this.registrarbtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.registrarbtn.Image = ((System.Drawing.Image)(resources.GetObject("registrarbtn.Image")));
            this.registrarbtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.registrarbtn.Name = "registrarbtn";
            this.registrarbtn.Size = new System.Drawing.Size(29, 24);
            this.registrarbtn.Text = "Buscar";
            this.registrarbtn.ToolTipText = "Buscar por ID: pulse para editar el ID y vuelva a pulsar para buscar";
            // 
            // borrarbtn
            // 
            this.borrarbtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.borrarbtn.Image = ((System.Drawing.Image)(resources.GetObject("borrarbtn.Image")));
            this.borrarbtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.borrarbtn.Name = "borrarbtn";
            this.borrarbtn.Size = new System.Drawing.Size(29, 24);
            this.borrarbtn.Text = "Cancelar asignación";
            this.borrarbtn.ToolTipText = "Cancelar asignación (marcar como inactiva)";
            this.borrarbtn.Click += new System.EventHandler(this.borrarbtn_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 874);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1000, 26);
            this.statusStrip1.TabIndex = 27;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(78, 20);
            this.toolStripStatusLabel1.Text = "USUARIO: ";
            // 
            // sqlConnection1
            // 
            this.sqlConnection1.ConnectionString = "Data Source=E5\\\\S1;Initial Catalog=BD_ESCOLAR;User ID=sa;Password=hola1234;Encryp" +
    "t=False";
            this.sqlConnection1.FireInfoMessageEventOnUserErrors = false;
            // 
            // labelListaAsignaciones
            // 
            this.labelListaAsignaciones.AutoSize = true;
            this.labelListaAsignaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.labelListaAsignaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(55)))), ((int)(((byte)(75)))));
            this.labelListaAsignaciones.Location = new System.Drawing.Point(13, 350);
            this.labelListaAsignaciones.Name = "labelListaAsignaciones";
            this.labelListaAsignaciones.Size = new System.Drawing.Size(160, 17);
            this.labelListaAsignaciones.TabIndex = 31;
            this.labelListaAsignaciones.Text = "Asignaciones activas";
            // dgvAsignaciones
            // 
            this.dgvAsignaciones.AllowUserToAddRows = false;
            this.dgvAsignaciones.AllowUserToDeleteRows = false;
            this.dgvAsignaciones.AllowUserToResizeRows = false;
            this.dgvAsignaciones.AutoGenerateColumns = false;
            this.dgvAsignaciones.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAsignaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAsignaciones.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(79)))), ((int)(((byte)(120)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAsignaciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAsignaciones.ColumnHeadersHeight = 29;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(231)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAsignaciones.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAsignaciones.EnableHeadersVisualStyles = false;
            this.dgvAsignaciones.Location = new System.Drawing.Point(13, 376);
            this.dgvAsignaciones.MultiSelect = false;
            this.dgvAsignaciones.Name = "dgvAsignaciones";
            this.dgvAsignaciones.ReadOnly = true;
            this.dgvAsignaciones.RowHeadersVisible = false;
            this.dgvAsignaciones.RowHeadersWidth = 51;
            this.dgvAsignaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAsignaciones.Size = new System.Drawing.Size(974, 480);
            this.dgvAsignaciones.TabIndex = 32;
            this.dgvAsignaciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idAsignacionColumn,
            this.maestroColumn,
            this.materiaColumn,
            this.grupoColumn,
            this.salonColumn,
            this.fechaInicioColumn,
            this.fechaFinColumn});
            this.dgvAsignaciones.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAsignaciones_CellClick);
            this.idAsignacionColumn.DataPropertyName = "id_asignacion";
            this.idAsignacionColumn.HeaderText = "ID";
            this.idAsignacionColumn.MinimumWidth = 55;
            this.idAsignacionColumn.Name = "id_asignacion";
            this.idAsignacionColumn.ReadOnly = true;
            this.maestroColumn.DataPropertyName = "nombre_maestro";
            this.maestroColumn.HeaderText = "Maestro";
            this.maestroColumn.MinimumWidth = 150;
            this.maestroColumn.Name = "nombre_maestro";
            this.maestroColumn.ReadOnly = true;
            this.materiaColumn.DataPropertyName = "nombre_materia";
            this.materiaColumn.HeaderText = "Materia";
            this.materiaColumn.MinimumWidth = 150;
            this.materiaColumn.Name = "nombre_materia";
            this.materiaColumn.ReadOnly = true;
            this.grupoColumn.DataPropertyName = "grupo";
            this.grupoColumn.HeaderText = "Grupo";
            this.grupoColumn.MinimumWidth = 65;
            this.grupoColumn.Name = "grupo";
            this.grupoColumn.ReadOnly = true;
            this.salonColumn.DataPropertyName = "salon";
            this.salonColumn.HeaderText = "Salón";
            this.salonColumn.MinimumWidth = 80;
            this.salonColumn.Name = "salon";
            this.salonColumn.ReadOnly = true;
            this.fechaInicioColumn.DataPropertyName = "fecha_inicio";
            this.fechaInicioColumn.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.fechaInicioColumn.HeaderText = "Inicio";
            this.fechaInicioColumn.MinimumWidth = 95;
            this.fechaInicioColumn.Name = "fecha_inicio";
            this.fechaInicioColumn.ReadOnly = true;
            this.fechaFinColumn.DataPropertyName = "fecha_fin";
            this.fechaFinColumn.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.fechaFinColumn.HeaderText = "Fin";
            this.fechaFinColumn.MinimumWidth = 95;
            this.fechaFinColumn.Name = "fecha_fin";
            this.fechaFinColumn.ReadOnly = true;
            // 
            // FRMAsignacionMaestroMateria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 900);
            this.Controls.Add(this.dgvAsignaciones);
            this.Controls.Add(this.labelListaAsignaciones);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.dtpFechaFin);
            this.Controls.Add(this.dtpFechaInicio);
            this.Controls.Add(this.cmbMaterias);
            this.Controls.Add(this.cmbMaestros);
            this.Controls.Add(this.textBoxObservaciones);
            this.Controls.Add(this.textBoxDescripcion);
            this.Controls.Add(this.textBoxSalon);
            this.Controls.Add(this.textBoxGrupo);
            this.Controls.Add(this.textBoxIdAsignacion);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1000, 900);
            this.Name = "FRMAsignacionMaestroMateria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Asignación de maestro y materia";
            this.Load += new System.EventHandler(this.FRMAsignacionMaestroMateria_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAsignaciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox textBoxIdAsignacion;
        private System.Windows.Forms.TextBox textBoxGrupo;
        private System.Windows.Forms.TextBox textBoxSalon;
        private System.Windows.Forms.TextBox textBoxDescripcion;
        private System.Windows.Forms.TextBox textBoxObservaciones;
        private System.Windows.Forms.ComboBox cmbMaestros;
        private System.Windows.Forms.ComboBox cmbMaterias;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem operacionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registrarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton savebtn;
        private System.Windows.Forms.ToolStripButton registrarbtn;
        private System.Windows.Forms.ToolStripButton borrarbtn;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Data.SqlClient.SqlConnection sqlConnection1;
        private System.Windows.Forms.Label labelListaAsignaciones;
        private System.Windows.Forms.DataGridView dgvAsignaciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn idAsignacionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn maestroColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn materiaColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn grupoColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn salonColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechaInicioColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechaFinColumn;
        private System.Windows.Forms.ToolStripButton nuevoBtn;
    }
}
