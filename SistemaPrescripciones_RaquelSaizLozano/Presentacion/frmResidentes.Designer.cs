namespace Presentacion
{
    partial class frmResidentes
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
            chkSigue = new CheckBox();
            label16 = new Label();
            cmbEstado = new ComboBox();
            txtidModif = new TextBox();
            dateModif = new DateTimePicker();
            txtMotivo = new TextBox();
            dateSalida = new DateTimePicker();
            dateEntrada = new DateTimePicker();
            txtHabitacion = new TextBox();
            txtDni = new TextBox();
            txtApellido2 = new TextBox();
            txtApellido1 = new TextBox();
            txtNombre = new TextBox();
            txtId = new TextBox();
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
            cmbEstadoBusqueda = new ComboBox();
            btnLimpiarBusqueda = new FontAwesome.Sharp.IconButton();
            btnBuscar = new FontAwesome.Sharp.IconButton();
            txtBusqueda = new TextBox();
            cmbFiltro = new ComboBox();
            label15 = new Label();
            label14 = new Label();
            pnlData = new Panel();
            dtgvResi = new DataGridView();
            btnSeleccionar = new DataGridViewButtonColumn();
            idResidente = new DataGridViewTextBoxColumn();
            nombre = new DataGridViewTextBoxColumn();
            apellido1 = new DataGridViewTextBoxColumn();
            apellido2 = new DataGridViewTextBoxColumn();
            dni = new DataGridViewTextBoxColumn();
            numeroHab = new DataGridViewTextBoxColumn();
            fechaEntrada = new DataGridViewTextBoxColumn();
            fechaSalida = new DataGridViewTextBoxColumn();
            motivSalida = new DataGridViewTextBoxColumn();
            fechaModif = new DataGridViewTextBoxColumn();
            idUsuarioModif = new DataGridViewTextBoxColumn();
            estado = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvResi).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(chkSigue);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(cmbEstado);
            panel1.Controls.Add(txtidModif);
            panel1.Controls.Add(dateModif);
            panel1.Controls.Add(txtMotivo);
            panel1.Controls.Add(dateSalida);
            panel1.Controls.Add(dateEntrada);
            panel1.Controls.Add(txtHabitacion);
            panel1.Controls.Add(txtDni);
            panel1.Controls.Add(txtApellido2);
            panel1.Controls.Add(txtApellido1);
            panel1.Controls.Add(txtNombre);
            panel1.Controls.Add(txtId);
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
            panel1.Size = new Size(400, 620);
            panel1.TabIndex = 0;
            // 
            // chkSigue
            // 
            chkSigue.AutoSize = true;
            chkSigue.Location = new Point(200, 322);
            chkSigue.Name = "chkSigue";
            chkSigue.Size = new Size(35, 19);
            chkSigue.TabIndex = 31;
            chkSigue.Text = "Sí";
            chkSigue.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(12, 326);
            label16.Name = "label16";
            label16.Size = new Size(182, 15);
            label16.TabIndex = 30;
            label16.Text = "El residente sigue en la residencia";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(169, 414);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(121, 23);
            cmbEstado.TabIndex = 29;
            // 
            // txtidModif
            // 
            txtidModif.Location = new Point(169, 385);
            txtidModif.Name = "txtidModif";
            txtidModif.Size = new Size(59, 23);
            txtidModif.TabIndex = 28;
            // 
            // dateModif
            // 
            dateModif.Location = new Point(169, 356);
            dateModif.Name = "dateModif";
            dateModif.Size = new Size(212, 23);
            dateModif.TabIndex = 27;
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(169, 287);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(212, 23);
            txtMotivo.TabIndex = 26;
            // 
            // dateSalida
            // 
            dateSalida.Location = new Point(169, 258);
            dateSalida.Name = "dateSalida";
            dateSalida.Size = new Size(212, 23);
            dateSalida.TabIndex = 25;
            // 
            // dateEntrada
            // 
            dateEntrada.Location = new Point(169, 230);
            dateEntrada.Name = "dateEntrada";
            dateEntrada.Size = new Size(212, 23);
            dateEntrada.TabIndex = 24;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(169, 200);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(59, 23);
            txtHabitacion.TabIndex = 23;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(169, 171);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(212, 23);
            txtDni.TabIndex = 22;
            // 
            // txtApellido2
            // 
            txtApellido2.Location = new Point(169, 142);
            txtApellido2.Name = "txtApellido2";
            txtApellido2.Size = new Size(212, 23);
            txtApellido2.TabIndex = 21;
            // 
            // txtApellido1
            // 
            txtApellido1.Location = new Point(169, 111);
            txtApellido1.Name = "txtApellido1";
            txtApellido1.Size = new Size(212, 23);
            txtApellido1.TabIndex = 20;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(169, 81);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(212, 23);
            txtNombre.TabIndex = 19;
            // 
            // txtId
            // 
            txtId.Location = new Point(169, 52);
            txtId.Name = "txtId";
            txtId.Size = new Size(59, 23);
            txtId.TabIndex = 18;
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
            btnEliminar.Text = "Eliminar Residente";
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
            btnCrear.IconChar = FontAwesome.Sharp.IconChar.User;
            btnCrear.IconColor = Color.Black;
            btnCrear.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnCrear.IconSize = 28;
            btnCrear.Location = new Point(110, 458);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(159, 31);
            btnCrear.TabIndex = 15;
            btnCrear.Text = "Crear Residente";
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
            btnGuardar.Text = "Guardar Residente";
            btnGuardar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(12, 177);
            label13.Name = "label13";
            label13.Size = new Size(30, 17);
            label13.TabIndex = 12;
            label13.Text = "DNI";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(12, 148);
            label12.Name = "label12";
            label12.Size = new Size(112, 17);
            label12.TabIndex = 11;
            label12.Text = "Segundo Apellido";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(12, 117);
            label11.Name = "label11";
            label11.Size = new Size(98, 17);
            label11.TabIndex = 10;
            label11.Text = "Primer Apellido";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(12, 87);
            label10.Name = "label10";
            label10.Size = new Size(57, 17);
            label10.TabIndex = 9;
            label10.Text = "Nombre";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(12, 420);
            label9.Name = "label9";
            label9.Size = new Size(48, 17);
            label9.TabIndex = 8;
            label9.Text = "Estado";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 391);
            label8.Name = "label8";
            label8.Size = new Size(147, 17);
            label8.TabIndex = 7;
            label8.Text = "Id Usuario Modificación";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 362);
            label7.Name = "label7";
            label7.Size = new Size(139, 17);
            label7.TabIndex = 6;
            label7.Text = "Fecha de Modificación";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 293);
            label6.Name = "label6";
            label6.Size = new Size(107, 17);
            label6.TabIndex = 5;
            label6.Text = "Motivo de Salida";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 236);
            label5.Name = "label5";
            label5.Size = new Size(109, 17);
            label5.TabIndex = 4;
            label5.Text = "Fecha de entrada";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 264);
            label4.Name = "label4";
            label4.Size = new Size(99, 17);
            label4.TabIndex = 3;
            label4.Text = "Fecha de Salida";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 206);
            label3.Name = "label3";
            label3.Size = new Size(139, 17);
            label3.TabIndex = 2;
            label3.Text = "Número de habitación";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 58);
            label2.Name = "label2";
            label2.Size = new Size(80, 17);
            label2.TabIndex = 1;
            label2.Text = "Id Residente";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(72, 9);
            label1.Name = "label1";
            label1.Size = new Size(241, 25);
            label1.TabIndex = 0;
            label1.Text = "Información del residente";
            // 
            // panel2
            // 
            panel2.Controls.Add(cmbEstadoBusqueda);
            panel2.Controls.Add(btnLimpiarBusqueda);
            panel2.Controls.Add(btnBuscar);
            panel2.Controls.Add(txtBusqueda);
            panel2.Controls.Add(cmbFiltro);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(label14);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(400, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1372, 101);
            panel2.TabIndex = 1;
            // 
            // cmbEstadoBusqueda
            // 
            cmbEstadoBusqueda.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEstadoBusqueda.FormattingEnabled = true;
            cmbEstadoBusqueda.Location = new Point(548, 34);
            cmbEstadoBusqueda.Name = "cmbEstadoBusqueda";
            cmbEstadoBusqueda.Size = new Size(188, 29);
            cmbEstadoBusqueda.TabIndex = 6;
            cmbEstadoBusqueda.Visible = false;
            // 
            // btnLimpiarBusqueda
            // 
            btnLimpiarBusqueda.FlatStyle = FlatStyle.Flat;
            btnLimpiarBusqueda.IconChar = FontAwesome.Sharp.IconChar.Broom;
            btnLimpiarBusqueda.IconColor = Color.Black;
            btnLimpiarBusqueda.IconFont = FontAwesome.Sharp.IconFont.Solid;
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
            btnBuscar.IconFont = FontAwesome.Sharp.IconFont.Solid;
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
            label14.Location = new Point(39, 24);
            label14.Name = "label14";
            label14.Size = new Size(155, 37);
            label14.TabIndex = 0;
            label14.Text = "Residentes";
            // 
            // pnlData
            // 
            pnlData.AutoScroll = true;
            pnlData.Controls.Add(dtgvResi);
            pnlData.Dock = DockStyle.Bottom;
            pnlData.Location = new Point(400, 99);
            pnlData.Name = "pnlData";
            pnlData.Size = new Size(1372, 521);
            pnlData.TabIndex = 2;
            // 
            // dtgvResi
            // 
            dtgvResi.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.Padding = new Padding(2);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtgvResi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtgvResi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvResi.Columns.AddRange(new DataGridViewColumn[] { btnSeleccionar, idResidente, nombre, apellido1, apellido2, dni, numeroHab, fechaEntrada, fechaSalida, motivSalida, fechaModif, idUsuarioModif, estado });
            dtgvResi.Dock = DockStyle.Fill;
            dtgvResi.Location = new Point(0, 0);
            dtgvResi.MultiSelect = false;
            dtgvResi.Name = "dtgvResi";
            dtgvResi.ReadOnly = true;
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dtgvResi.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dtgvResi.RowTemplate.Height = 28;
            dtgvResi.Size = new Size(1372, 521);
            dtgvResi.TabIndex = 0;
            dtgvResi.CellContentClick += dtgvResi_CellContentClick;
            dtgvResi.CellPainting += dtgvResi_CellPainting;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.HeaderText = "";
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.ReadOnly = true;
            btnSeleccionar.UseColumnTextForButtonValue = true;
            btnSeleccionar.Width = 30;
            // 
            // idResidente
            // 
            idResidente.DataPropertyName = "idResidente";
            idResidente.HeaderText = "IdResidente";
            idResidente.Name = "idResidente";
            idResidente.ReadOnly = true;
            idResidente.Width = 50;
            // 
            // nombre
            // 
            nombre.DataPropertyName = "nombre";
            nombre.HeaderText = "Nombre";
            nombre.Name = "nombre";
            nombre.ReadOnly = true;
            nombre.Width = 150;
            // 
            // apellido1
            // 
            apellido1.DataPropertyName = "apellido1";
            apellido1.HeaderText = "Primer Apellido";
            apellido1.Name = "apellido1";
            apellido1.ReadOnly = true;
            apellido1.Width = 150;
            // 
            // apellido2
            // 
            apellido2.DataPropertyName = "apellido2";
            apellido2.HeaderText = "Segundo Apellido";
            apellido2.Name = "apellido2";
            apellido2.ReadOnly = true;
            apellido2.Width = 150;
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
            // fechaEntrada
            // 
            fechaEntrada.DataPropertyName = "fechaEntrada";
            fechaEntrada.HeaderText = "Fecha de Entrada";
            fechaEntrada.Name = "fechaEntrada";
            fechaEntrada.ReadOnly = true;
            fechaEntrada.Width = 200;
            // 
            // fechaSalida
            // 
            fechaSalida.DataPropertyName = "fechaSalida";
            fechaSalida.HeaderText = "Fecha de Salida";
            fechaSalida.Name = "fechaSalida";
            fechaSalida.ReadOnly = true;
            fechaSalida.Width = 200;
            // 
            // motivSalida
            // 
            motivSalida.DataPropertyName = "motivSalida";
            motivSalida.HeaderText = "Motivo de  Salida";
            motivSalida.Name = "motivSalida";
            motivSalida.ReadOnly = true;
            motivSalida.Width = 250;
            // 
            // fechaModif
            // 
            fechaModif.DataPropertyName = "fechaModif";
            fechaModif.HeaderText = "Fecha de Modificación";
            fechaModif.Name = "fechaModif";
            fechaModif.ReadOnly = true;
            fechaModif.Width = 200;
            // 
            // idUsuarioModif
            // 
            idUsuarioModif.DataPropertyName = "idUsuarioModif";
            idUsuarioModif.HeaderText = "IdUsuario Modificación";
            idUsuarioModif.Name = "idUsuarioModif";
            idUsuarioModif.ReadOnly = true;
            idUsuarioModif.Width = 50;
            // 
            // estado
            // 
            estado.DataPropertyName = "estado";
            estado.HeaderText = "Estado";
            estado.Name = "estado";
            estado.ReadOnly = true;
            estado.Width = 50;
            // 
            // frmResidentes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1772, 620);
            Controls.Add(pnlData);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "frmResidentes";
            Text = "frmResidentes";
            Load += frmResidentes_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgvResi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label13;
        private Label label12;
        private FontAwesome.Sharp.IconButton btnCrear;
        private FontAwesome.Sharp.IconButton btnGuardar;
        private FontAwesome.Sharp.IconButton btnEliminar;
        private FontAwesome.Sharp.IconButton btnLimpiarInfo;
        private Panel panel2;
        private Label label14;
        private FontAwesome.Sharp.IconButton btnLimpiarBusqueda;
        private FontAwesome.Sharp.IconButton btnBuscar;
        private TextBox txtBusqueda;
        private ComboBox cmbFiltro;
        private Label label15;
        private Panel pnlData;
        private DataGridView dtgvResi;
        private TextBox txtidModif;
        private DateTimePicker dateModif;
        private TextBox txtMotivo;
        private DateTimePicker dateSalida;
        private DateTimePicker dateEntrada;
        private TextBox txtHabitacion;
        private TextBox txtDni;
        private TextBox txtApellido2;
        private TextBox txtApellido1;
        private TextBox txtNombre;
        private TextBox txtId;
        private ComboBox cmbEstado;
        private DataGridViewButtonColumn btnSeleccionar;
        private DataGridViewTextBoxColumn idResidente;
        private DataGridViewTextBoxColumn nombre;
        private DataGridViewTextBoxColumn apellido1;
        private DataGridViewTextBoxColumn apellido2;
        private DataGridViewTextBoxColumn dni;
        private DataGridViewTextBoxColumn numeroHab;
        private DataGridViewTextBoxColumn fechaEntrada;
        private DataGridViewTextBoxColumn fechaSalida;
        private DataGridViewTextBoxColumn motivSalida;
        private DataGridViewTextBoxColumn fechaModif;
        private DataGridViewTextBoxColumn idUsuarioModif;
        private DataGridViewTextBoxColumn estado;
        private CheckBox chkSigue;
        private Label label16;
        private ComboBox cmbEstadoBusqueda;
    }
}