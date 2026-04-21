namespace Presentacion
{
    partial class frmPrescripciones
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            txtidResi = new TextBox();
            txtDni = new TextBox();
            txtHabitacion = new TextBox();
            label16 = new Label();
            cmbEstado = new ComboBox();
            txtNombreResi = new TextBox();
            dateAlta = new DateTimePicker();
            dateModificacion = new DateTimePicker();
            txtidModif = new TextBox();
            txtApellido = new TextBox();
            txtLaboratorio = new TextBox();
            txtPautas = new TextBox();
            txtNombreMed = new TextBox();
            txtIdPrescripcion = new TextBox();
            btnEliminar = new FontAwesome.Sharp.IconButton();
            btnLimpiarInfo = new FontAwesome.Sharp.IconButton();
            btnCrear = new FontAwesome.Sharp.IconButton();
            btnGuardar = new FontAwesome.Sharp.IconButton();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            cbmEstadoBusqueda = new ComboBox();
            btnImprimir = new FontAwesome.Sharp.IconButton();
            btnLimpiarBusqueda = new FontAwesome.Sharp.IconButton();
            btnBuscar = new FontAwesome.Sharp.IconButton();
            txtBusqueda = new TextBox();
            cmbFiltro = new ComboBox();
            label15 = new Label();
            label14 = new Label();
            dtgvPrescripciones = new DataGridView();
            btnSeleccionar = new DataGridViewButtonColumn();
            idPrescripcion = new DataGridViewTextBoxColumn();
            nombreMedicacion = new DataGridViewTextBoxColumn();
            pautasDia = new DataGridViewTextBoxColumn();
            laboratorio = new DataGridViewTextBoxColumn();
            fechaAlta = new DataGridViewTextBoxColumn();
            idUsuarioModif = new DataGridViewTextBoxColumn();
            fechaModif = new DataGridViewTextBoxColumn();
            estado = new DataGridViewTextBoxColumn();
            idResidente = new DataGridViewTextBoxColumn();
            nombreResidente = new DataGridViewTextBoxColumn();
            apellido1 = new DataGridViewTextBoxColumn();
            dni = new DataGridViewTextBoxColumn();
            numeroHab = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvPrescripciones).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(txtidResi);
            panel1.Controls.Add(txtDni);
            panel1.Controls.Add(txtHabitacion);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(cmbEstado);
            panel1.Controls.Add(txtNombreResi);
            panel1.Controls.Add(dateAlta);
            panel1.Controls.Add(dateModificacion);
            panel1.Controls.Add(txtidModif);
            panel1.Controls.Add(txtApellido);
            panel1.Controls.Add(txtLaboratorio);
            panel1.Controls.Add(txtPautas);
            panel1.Controls.Add(txtNombreMed);
            panel1.Controls.Add(txtIdPrescripcion);
            panel1.Controls.Add(btnEliminar);
            panel1.Controls.Add(btnLimpiarInfo);
            panel1.Controls.Add(btnCrear);
            panel1.Controls.Add(btnGuardar);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 638);
            panel1.TabIndex = 1;
            // 
            // txtidResi
            // 
            txtidResi.Location = new Point(169, 286);
            txtidResi.Name = "txtidResi";
            txtidResi.Size = new Size(66, 23);
            txtidResi.TabIndex = 34;
            txtidResi.TextChanged += txtidResi_TextChanged;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(169, 402);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(212, 23);
            txtDni.TabIndex = 33;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(169, 373);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(66, 23);
            txtHabitacion.TabIndex = 32;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(13, 403);
            label16.Name = "label16";
            label16.Size = new Size(27, 17);
            label16.TabIndex = 30;
            label16.Text = "Dni";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(169, 259);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(121, 23);
            cmbEstado.TabIndex = 29;
            // 
            // txtNombreResi
            // 
            txtNombreResi.Location = new Point(169, 315);
            txtNombreResi.Name = "txtNombreResi";
            txtNombreResi.Size = new Size(212, 23);
            txtNombreResi.TabIndex = 26;
            // 
            // dateAlta
            // 
            dateAlta.Location = new Point(169, 173);
            dateAlta.Name = "dateAlta";
            dateAlta.Size = new Size(212, 23);
            dateAlta.TabIndex = 25;
            // 
            // dateModificacion
            // 
            dateModificacion.Location = new Point(169, 230);
            dateModificacion.Name = "dateModificacion";
            dateModificacion.Size = new Size(212, 23);
            dateModificacion.TabIndex = 24;
            // 
            // txtidModif
            // 
            txtidModif.Location = new Point(169, 200);
            txtidModif.Name = "txtidModif";
            txtidModif.Size = new Size(59, 23);
            txtidModif.TabIndex = 23;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(169, 344);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(212, 23);
            txtApellido.TabIndex = 22;
            // 
            // txtLaboratorio
            // 
            txtLaboratorio.Location = new Point(169, 142);
            txtLaboratorio.Name = "txtLaboratorio";
            txtLaboratorio.Size = new Size(212, 23);
            txtLaboratorio.TabIndex = 21;
            // 
            // txtPautas
            // 
            txtPautas.Location = new Point(169, 111);
            txtPautas.Name = "txtPautas";
            txtPautas.Size = new Size(66, 23);
            txtPautas.TabIndex = 20;
            // 
            // txtNombreMed
            // 
            txtNombreMed.Location = new Point(169, 81);
            txtNombreMed.Name = "txtNombreMed";
            txtNombreMed.Size = new Size(212, 23);
            txtNombreMed.TabIndex = 19;
            // 
            // txtIdPrescripcion
            // 
            txtIdPrescripcion.Location = new Point(169, 52);
            txtIdPrescripcion.Name = "txtIdPrescripcion";
            txtIdPrescripcion.Size = new Size(59, 23);
            txtIdPrescripcion.TabIndex = 18;
            // 
            // btnEliminar
            // 
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            btnEliminar.IconColor = Color.Black;
            btnEliminar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnEliminar.IconSize = 28;
            btnEliminar.Location = new Point(110, 568);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(159, 31);
            btnEliminar.TabIndex = 17;
            btnEliminar.Text = "Eliminar Prescripción";
            btnEliminar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiarInfo
            // 
            btnLimpiarInfo.FlatStyle = FlatStyle.Flat;
            btnLimpiarInfo.IconChar = FontAwesome.Sharp.IconChar.Broom;
            btnLimpiarInfo.IconColor = Color.Black;
            btnLimpiarInfo.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnLimpiarInfo.IconSize = 28;
            btnLimpiarInfo.Location = new Point(110, 532);
            btnLimpiarInfo.Name = "btnLimpiarInfo";
            btnLimpiarInfo.Size = new Size(159, 30);
            btnLimpiarInfo.TabIndex = 16;
            btnLimpiarInfo.Text = "Limpiar Información";
            btnLimpiarInfo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLimpiarInfo.UseVisualStyleBackColor = true;
            btnLimpiarInfo.Click += btnLimpiarInfo_Click;
            // 
            // btnCrear
            // 
            btnCrear.FlatStyle = FlatStyle.Flat;
            btnCrear.IconChar = FontAwesome.Sharp.IconChar.Pills;
            btnCrear.IconColor = Color.Black;
            btnCrear.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnCrear.IconSize = 28;
            btnCrear.Location = new Point(110, 458);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(159, 31);
            btnCrear.TabIndex = 15;
            btnCrear.Text = "Crear Prescripcion";
            btnCrear.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnGuardar.IconColor = Color.Black;
            btnGuardar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnGuardar.IconSize = 28;
            btnGuardar.Location = new Point(110, 495);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(159, 31);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar Prescripción";
            btnGuardar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(12, 236);
            label13.Name = "label13";
            label13.Size = new Size(139, 17);
            label13.TabIndex = 12;
            label13.Text = "Fecha de Modificación";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(12, 148);
            label12.Name = "label12";
            label12.Size = new Size(77, 17);
            label12.TabIndex = 11;
            label12.Text = "Laboratorio";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(12, 117);
            label11.Name = "label11";
            label11.Size = new Size(82, 17);
            label11.TabIndex = 10;
            label11.Text = "Pautas al día";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(12, 87);
            label10.Name = "label10";
            label10.Size = new Size(128, 17);
            label10.TabIndex = 9;
            label10.Text = "Nombre Medicación";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(12, 265);
            label9.Name = "label9";
            label9.Size = new Size(119, 17);
            label9.TabIndex = 8;
            label9.Text = "Estado Medicación";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 293);
            label8.Name = "label8";
            label8.Size = new Size(80, 17);
            label8.TabIndex = 7;
            label8.Text = "Id Residente";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 350);
            label7.Name = "label7";
            label7.Size = new Size(98, 17);
            label7.TabIndex = 6;
            label7.Text = "Primer Apellido";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(13, 321);
            label6.Name = "label6";
            label6.Size = new Size(118, 17);
            label6.TabIndex = 5;
            label6.Text = "Nombre Residente";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(10, 177);
            label5.Name = "label5";
            label5.Size = new Size(157, 17);
            label5.TabIndex = 4;
            label5.Text = "Fecha de Alta Medicación";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 379);
            label4.Name = "label4";
            label4.Size = new Size(141, 17);
            label4.TabIndex = 3;
            label4.Text = "Número de Habitación";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 206);
            label3.Name = "label3";
            label3.Size = new Size(147, 17);
            label3.TabIndex = 2;
            label3.Text = "Id Usuario Modificación";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 58);
            label2.Name = "label2";
            label2.Size = new Size(94, 17);
            label2.TabIndex = 1;
            label2.Text = "Id Prescripcion";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(53, 9);
            label1.Name = "label1";
            label1.Size = new Size(237, 25);
            label1.TabIndex = 0;
            label1.Text = "Información prescripción";
            // 
            // panel2
            // 
            panel2.Controls.Add(cbmEstadoBusqueda);
            panel2.Controls.Add(btnImprimir);
            panel2.Controls.Add(btnLimpiarBusqueda);
            panel2.Controls.Add(btnBuscar);
            panel2.Controls.Add(txtBusqueda);
            panel2.Controls.Add(cmbFiltro);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(label14);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(400, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(923, 101);
            panel2.TabIndex = 2;
            // 
            // cbmEstadoBusqueda
            // 
            cbmEstadoBusqueda.DropDownStyle = ComboBoxStyle.DropDownList;
            cbmEstadoBusqueda.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbmEstadoBusqueda.FormattingEnabled = true;
            cbmEstadoBusqueda.Location = new Point(548, 33);
            cbmEstadoBusqueda.Name = "cbmEstadoBusqueda";
            cbmEstadoBusqueda.Size = new Size(188, 29);
            cbmEstadoBusqueda.TabIndex = 7;
            cbmEstadoBusqueda.Visible = false;
            // 
            // btnImprimir
            // 
            btnImprimir.FlatStyle = FlatStyle.Flat;
            btnImprimir.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnImprimir.IconColor = Color.Black;
            btnImprimir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnImprimir.IconSize = 20;
            btnImprimir.Location = new Point(839, 36);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(34, 28);
            btnImprimir.TabIndex = 6;
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // btnLimpiarBusqueda
            // 
            btnLimpiarBusqueda.FlatStyle = FlatStyle.Flat;
            btnLimpiarBusqueda.IconChar = FontAwesome.Sharp.IconChar.Broom;
            btnLimpiarBusqueda.IconColor = Color.Black;
            btnLimpiarBusqueda.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLimpiarBusqueda.IconSize = 20;
            btnLimpiarBusqueda.Location = new Point(799, 35);
            btnLimpiarBusqueda.Name = "btnLimpiarBusqueda";
            btnLimpiarBusqueda.Size = new Size(34, 28);
            btnLimpiarBusqueda.TabIndex = 5;
            btnLimpiarBusqueda.UseVisualStyleBackColor = true;
            btnLimpiarBusqueda.Click += btnLimpiarBusqueda_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.IconChar = FontAwesome.Sharp.IconChar.Search;
            btnBuscar.IconColor = Color.Black;
            btnBuscar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnBuscar.IconSize = 20;
            btnBuscar.Location = new Point(759, 35);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(34, 28);
            btnBuscar.TabIndex = 4;
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtBusqueda
            // 
            txtBusqueda.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusqueda.Location = new Point(548, 35);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.Size = new Size(188, 29);
            txtBusqueda.TabIndex = 3;
            // 
            // cmbFiltro
            // 
            cmbFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltro.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbFiltro.FormattingEnabled = true;
            cmbFiltro.Location = new Point(353, 35);
            cmbFiltro.Name = "cmbFiltro";
            cmbFiltro.Size = new Size(180, 29);
            cmbFiltro.TabIndex = 2;
            cmbFiltro.SelectedIndexChanged += cmbFiltro_SelectedIndexChanged;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(260, 41);
            label15.Name = "label15";
            label15.Size = new Size(87, 21);
            label15.TabIndex = 1;
            label15.Text = "Buscar por:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(39, 35);
            label14.Name = "label14";
            label14.Size = new Size(202, 37);
            label14.TabIndex = 0;
            label14.Text = "Prescripciones";
            // 
            // dtgvPrescripciones
            // 
            dtgvPrescripciones.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.Padding = new Padding(2);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtgvPrescripciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtgvPrescripciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvPrescripciones.Columns.AddRange(new DataGridViewColumn[] { btnSeleccionar, idPrescripcion, nombreMedicacion, pautasDia, laboratorio, fechaAlta, idUsuarioModif, fechaModif, estado, idResidente, nombreResidente, apellido1, dni, numeroHab });
            dtgvPrescripciones.Dock = DockStyle.Fill;
            dtgvPrescripciones.Location = new Point(400, 101);
            dtgvPrescripciones.MultiSelect = false;
            dtgvPrescripciones.Name = "dtgvPrescripciones";
            dtgvPrescripciones.ReadOnly = true;
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dtgvPrescripciones.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dtgvPrescripciones.RowTemplate.Height = 28;
            dtgvPrescripciones.Size = new Size(923, 537);
            dtgvPrescripciones.TabIndex = 3;
            dtgvPrescripciones.CellContentClick += dtgvPrescripciones_CellContentClick;
            dtgvPrescripciones.CellPainting += dtgvPrescripciones_CellPainting;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.HeaderText = "";
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.ReadOnly = true;
            btnSeleccionar.UseColumnTextForButtonValue = true;
            btnSeleccionar.Width = 30;
            // 
            // idPrescripcion
            // 
            idPrescripcion.DataPropertyName = "idPrescripcion";
            idPrescripcion.HeaderText = "IdPrescripcion";
            idPrescripcion.Name = "idPrescripcion";
            idPrescripcion.ReadOnly = true;
            idPrescripcion.Width = 200;
            // 
            // nombreMedicacion
            // 
            nombreMedicacion.DataPropertyName = "nombreMed";
            nombreMedicacion.HeaderText = "Nombre Medicación";
            nombreMedicacion.Name = "nombreMedicacion";
            nombreMedicacion.ReadOnly = true;
            nombreMedicacion.Width = 250;
            // 
            // pautasDia
            // 
            pautasDia.DataPropertyName = "pautasDia";
            pautasDia.HeaderText = "Puatas al Día";
            pautasDia.Name = "pautasDia";
            pautasDia.ReadOnly = true;
            pautasDia.Width = 200;
            // 
            // laboratorio
            // 
            laboratorio.DataPropertyName = "laboratorio";
            laboratorio.HeaderText = "Laboratorio";
            laboratorio.Name = "laboratorio";
            laboratorio.ReadOnly = true;
            // 
            // fechaAlta
            // 
            fechaAlta.DataPropertyName = "fechaAlta";
            fechaAlta.HeaderText = "Alta Prescripción";
            fechaAlta.Name = "fechaAlta";
            fechaAlta.ReadOnly = true;
            fechaAlta.Width = 200;
            // 
            // idUsuarioModif
            // 
            idUsuarioModif.DataPropertyName = "idUsuarioModif";
            idUsuarioModif.HeaderText = "IdUsuario Modificación";
            idUsuarioModif.Name = "idUsuarioModif";
            idUsuarioModif.ReadOnly = true;
            idUsuarioModif.Width = 50;
            // 
            // fechaModif
            // 
            fechaModif.DataPropertyName = "fechaModif";
            fechaModif.HeaderText = "Fecha de modificación";
            fechaModif.Name = "fechaModif";
            fechaModif.ReadOnly = true;
            // 
            // estado
            // 
            estado.DataPropertyName = "estado";
            estado.HeaderText = "Estado";
            estado.Name = "estado";
            estado.ReadOnly = true;
            estado.Width = 50;
            // 
            // idResidente
            // 
            idResidente.DataPropertyName = "idResidente";
            idResidente.HeaderText = "IdResidente";
            idResidente.Name = "idResidente";
            idResidente.ReadOnly = true;
            idResidente.Width = 50;
            // 
            // nombreResidente
            // 
            nombreResidente.DataPropertyName = "nombreResidente";
            nombreResidente.HeaderText = "Nombre";
            nombreResidente.Name = "nombreResidente";
            nombreResidente.ReadOnly = true;
            nombreResidente.Width = 150;
            // 
            // apellido1
            // 
            apellido1.DataPropertyName = "apellido1";
            apellido1.HeaderText = "Primer Apellido";
            apellido1.Name = "apellido1";
            apellido1.ReadOnly = true;
            apellido1.Width = 150;
            // 
            // dni
            // 
            dni.DataPropertyName = "dni";
            dni.HeaderText = "DNI";
            dni.Name = "dni";
            dni.ReadOnly = true;
            dni.Width = 50;
            // 
            // numeroHab
            // 
            numeroHab.DataPropertyName = "numeroHab";
            numeroHab.HeaderText = "Numero Habitación";
            numeroHab.Name = "numeroHab";
            numeroHab.ReadOnly = true;
            numeroHab.Width = 75;
            // 
            // frmPrescripciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1323, 638);
            Controls.Add(dtgvPrescripciones);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "frmPrescripciones";
            Text = "frmPrescripciones";
            Load += frmPrescripciones_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvPrescripciones).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private CheckBox chkSigue;
        private Label label16;
        private ComboBox cmbEstado;
        private TextBox txt;
        private DateTimePicker dateModif;
        private TextBox txtNombreResi;
        private DateTimePicker dateAlta;
        private DateTimePicker dateModificacion;
        private TextBox txtidModif;
        private TextBox txtApellido;
        private TextBox txtLaboratorio;
        private TextBox txtPautas;
        private TextBox txtNombreMed;
        private TextBox txtIdPrescripcion;
        private FontAwesome.Sharp.IconButton btnEliminar;
        private FontAwesome.Sharp.IconButton btnLimpiarInfo;
        private FontAwesome.Sharp.IconButton btnCrear;
        private FontAwesome.Sharp.IconButton btnGuardar;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel2;
        private FontAwesome.Sharp.IconButton btnImprimir;
        private FontAwesome.Sharp.IconButton btnLimpiarBusqueda;
        private FontAwesome.Sharp.IconButton btnBuscar;
        private TextBox txtBusqueda;
        private ComboBox cmbFiltro;
        private Label label15;
        private Label label14;
        private DataGridView dtgvPrescripciones;
        private Label label7;
        private TextBox txtHabitacion;
        private TextBox txtidResi;
        private TextBox txtDni;
        private DataGridViewButtonColumn btnSeleccionar;
        private DataGridViewTextBoxColumn idPrescripcion;
        private DataGridViewTextBoxColumn nombreMedicacion;
        private DataGridViewTextBoxColumn pautasDia;
        private DataGridViewTextBoxColumn laboratorio;
        private DataGridViewTextBoxColumn fechaAlta;
        private DataGridViewTextBoxColumn idUsuarioModif;
        private DataGridViewTextBoxColumn fechaModif;
        private DataGridViewTextBoxColumn estado;
        private DataGridViewTextBoxColumn idResidente;
        private DataGridViewTextBoxColumn nombreResidente;
        private DataGridViewTextBoxColumn apellido1;
        private DataGridViewTextBoxColumn dni;
        private DataGridViewTextBoxColumn numeroHab;
        private ComboBox cbmEstadoBusqueda;
    }
}