namespace EjercicioReservaSalas
{
    partial class FormularioPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormularioPrincipal));
            pnlLogin = new Panel();
            btnSalir = new FontAwesome.Sharp.IconButton();
            btnCancelar = new FontAwesome.Sharp.IconButton();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            pwdContra = new TextBox();
            txtUsuario = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pnlReservas = new Panel();
            btnCerrarSesion = new FontAwesome.Sharp.IconButton();
            lblNombre = new Label();
            label3 = new Label();
            errorUsuario = new ErrorProvider(components);
            errorContra = new ErrorProvider(components);
            pnlInfoReservas = new Panel();
            btnReservar = new FontAwesome.Sharp.IconButton();
            chkVegetal = new CheckBox();
            chkJamon = new CheckBox();
            chkCruasan = new CheckBox();
            chkZumo = new CheckBox();
            chkCafe = new CheckBox();
            chkAgua = new CheckBox();
            lblDoisponibilidad = new Label();
            label6 = new Label();
            cboPersonas = new ComboBox();
            label5 = new Label();
            lblHora = new Label();
            label4 = new Label();
            lblSala = new Label();
            pnlData = new Panel();
            dgvSalas = new DataGridView();
            Horario = new DataGridViewTextBoxColumn();
            Sala1 = new DataGridViewTextBoxColumn();
            Sala2 = new DataGridViewTextBoxColumn();
            Sala3 = new DataGridViewTextBoxColumn();
            pnlLogin.SuspendLayout();
            pnlReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorUsuario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorContra).BeginInit();
            pnlInfoReservas.SuspendLayout();
            pnlData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSalas).BeginInit();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.Controls.Add(btnSalir);
            pnlLogin.Controls.Add(btnCancelar);
            pnlLogin.Controls.Add(iconButton1);
            pnlLogin.Controls.Add(pwdContra);
            pnlLogin.Controls.Add(txtUsuario);
            pnlLogin.Controls.Add(label2);
            pnlLogin.Controls.Add(label1);
            pnlLogin.Location = new Point(26, 12);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(1036, 100);
            pnlLogin.TabIndex = 0;
            // 
            // btnSalir
            // 
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnSalir.IconColor = Color.White;
            btnSalir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSalir.IconSize = 25;
            btnSalir.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalir.Location = new Point(898, 32);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(101, 42);
            btnSalir.TabIndex = 8;
            btnSalir.Text = "Salir";
            btnSalir.TextAlign = ContentAlignment.MiddleRight;
            btnSalir.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelar.IconChar = FontAwesome.Sharp.IconChar.Repeat;
            btnCancelar.IconColor = Color.White;
            btnCancelar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancelar.IconSize = 25;
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(678, 53);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(189, 33);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextAlign = ContentAlignment.MiddleRight;
            btnCancelar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // iconButton1
            // 
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            iconButton1.ForeColor = Color.Black;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.User;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 25;
            iconButton1.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton1.Location = new Point(678, 14);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(189, 33);
            iconButton1.TabIndex = 6;
            iconButton1.Text = "Iniciar Sesión";
            iconButton1.TextAlign = ContentAlignment.MiddleRight;
            iconButton1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton1.UseVisualStyleBackColor = true;
            iconButton1.Click += iconButton1_Click;
            // 
            // pwdContra
            // 
            pwdContra.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pwdContra.Location = new Point(280, 54);
            pwdContra.Name = "pwdContra";
            pwdContra.PasswordChar = '*';
            pwdContra.Size = new Size(316, 33);
            pwdContra.TabIndex = 3;
            pwdContra.UseSystemPasswordChar = true;
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(280, 15);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(316, 33);
            txtUsuario.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(114, 64);
            label2.Name = "label2";
            label2.Size = new Size(138, 25);
            label2.TabIndex = 1;
            label2.Text = "CONTRASEÑA";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(138, 23);
            label1.Name = "label1";
            label1.Size = new Size(96, 25);
            label1.TabIndex = 0;
            label1.Text = "USUARIO";
            // 
            // pnlReservas
            // 
            pnlReservas.Controls.Add(btnCerrarSesion);
            pnlReservas.Controls.Add(lblNombre);
            pnlReservas.Controls.Add(label3);
            pnlReservas.Location = new Point(26, 118);
            pnlReservas.Name = "pnlReservas";
            pnlReservas.Size = new Size(742, 58);
            pnlReservas.TabIndex = 1;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCerrarSesion.IconChar = FontAwesome.Sharp.IconChar.DoorOpen;
            btnCerrarSesion.IconColor = Color.White;
            btnCerrarSesion.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCerrarSesion.IconSize = 25;
            btnCerrarSesion.Location = new Point(500, 4);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(170, 51);
            btnCerrarSesion.TabIndex = 2;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.TextAlign = ContentAlignment.MiddleRight;
            btnCerrarSesion.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click_1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(173, 15);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(61, 25);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "label4";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(26, 15);
            label3.Name = "label3";
            label3.Size = new Size(126, 25);
            label3.TabIndex = 0;
            label3.Text = "BIENVENIDO";
            // 
            // errorUsuario
            // 
            errorUsuario.ContainerControl = this;
            // 
            // errorContra
            // 
            errorContra.ContainerControl = this;
            // 
            // pnlInfoReservas
            // 
            pnlInfoReservas.Controls.Add(btnReservar);
            pnlInfoReservas.Controls.Add(chkVegetal);
            pnlInfoReservas.Controls.Add(chkJamon);
            pnlInfoReservas.Controls.Add(chkCruasan);
            pnlInfoReservas.Controls.Add(chkZumo);
            pnlInfoReservas.Controls.Add(chkCafe);
            pnlInfoReservas.Controls.Add(chkAgua);
            pnlInfoReservas.Controls.Add(lblDoisponibilidad);
            pnlInfoReservas.Controls.Add(label6);
            pnlInfoReservas.Controls.Add(cboPersonas);
            pnlInfoReservas.Controls.Add(label5);
            pnlInfoReservas.Controls.Add(lblHora);
            pnlInfoReservas.Controls.Add(label4);
            pnlInfoReservas.Controls.Add(lblSala);
            pnlInfoReservas.Location = new Point(774, 118);
            pnlInfoReservas.Name = "pnlInfoReservas";
            pnlInfoReservas.Size = new Size(288, 358);
            pnlInfoReservas.TabIndex = 2;
            // 
            // btnReservar
            // 
            btnReservar.FlatStyle = FlatStyle.Flat;
            btnReservar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReservar.IconChar = FontAwesome.Sharp.IconChar.CalendarCheck;
            btnReservar.IconColor = Color.White;
            btnReservar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnReservar.IconSize = 25;
            btnReservar.ImageAlign = ContentAlignment.TopLeft;
            btnReservar.Location = new Point(75, 283);
            btnReservar.Name = "btnReservar";
            btnReservar.Size = new Size(135, 37);
            btnReservar.TabIndex = 21;
            btnReservar.Text = "Reservar";
            btnReservar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReservar.UseVisualStyleBackColor = true;
            btnReservar.Click += btnReservar_Click_1;
            // 
            // chkVegetal
            // 
            chkVegetal.AutoSize = true;
            chkVegetal.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkVegetal.Location = new Point(180, 238);
            chkVegetal.Name = "chkVegetal";
            chkVegetal.Size = new Size(78, 24);
            chkVegetal.TabIndex = 20;
            chkVegetal.Text = "Vegetal";
            chkVegetal.UseVisualStyleBackColor = true;
            chkVegetal.CheckedChanged += chkVegetal_CheckedChanged;
            // 
            // chkJamon
            // 
            chkJamon.AutoSize = true;
            chkJamon.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkJamon.Location = new Point(180, 208);
            chkJamon.Name = "chkJamon";
            chkJamon.Size = new Size(71, 24);
            chkJamon.TabIndex = 19;
            chkJamon.Text = "Jamón";
            chkJamon.UseVisualStyleBackColor = true;
            chkJamon.CheckedChanged += chkJamon_CheckedChanged;
            // 
            // chkCruasan
            // 
            chkCruasan.AutoSize = true;
            chkCruasan.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkCruasan.Location = new Point(180, 178);
            chkCruasan.Name = "chkCruasan";
            chkCruasan.Size = new Size(72, 24);
            chkCruasan.TabIndex = 18;
            chkCruasan.Text = "Crusán";
            chkCruasan.UseVisualStyleBackColor = true;
            chkCruasan.CheckedChanged += chkCruasan_CheckedChanged;
            // 
            // chkZumo
            // 
            chkZumo.AutoSize = true;
            chkZumo.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkZumo.Location = new Point(39, 238);
            chkZumo.Name = "chkZumo";
            chkZumo.Size = new Size(141, 24);
            chkZumo.TabIndex = 17;
            chkZumo.Text = "Zumo de naranja";
            chkZumo.UseVisualStyleBackColor = true;
            // 
            // chkCafe
            // 
            chkCafe.AutoSize = true;
            chkCafe.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkCafe.Location = new Point(39, 208);
            chkCafe.Name = "chkCafe";
            chkCafe.Size = new Size(108, 24);
            chkCafe.TabIndex = 16;
            chkCafe.Text = "Café y leche";
            chkCafe.UseVisualStyleBackColor = true;
            chkCafe.CheckedChanged += chkCafe_CheckedChanged;
            // 
            // chkAgua
            // 
            chkAgua.AutoSize = true;
            chkAgua.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkAgua.Location = new Point(39, 178);
            chkAgua.Name = "chkAgua";
            chkAgua.Size = new Size(63, 24);
            chkAgua.TabIndex = 15;
            chkAgua.Text = "Agua";
            chkAgua.UseVisualStyleBackColor = true;
            chkAgua.CheckedChanged += chkAgua_CheckedChanged;
            // 
            // lblDoisponibilidad
            // 
            lblDoisponibilidad.AutoSize = true;
            lblDoisponibilidad.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoisponibilidad.Location = new Point(60, 13);
            lblDoisponibilidad.Name = "lblDoisponibilidad";
            lblDoisponibilidad.Size = new Size(141, 25);
            lblDoisponibilidad.TabIndex = 9;
            lblDoisponibilidad.Text = "Disponibilidad";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(75, 155);
            label6.Name = "label6";
            label6.Size = new Size(118, 20);
            label6.TabIndex = 5;
            label6.Text = "Camida y bebida";
            // 
            // cboPersonas
            // 
            cboPersonas.FormattingEnabled = true;
            cboPersonas.Location = new Point(38, 98);
            cboPersonas.Name = "cboPersonas";
            cboPersonas.Size = new Size(204, 23);
            cboPersonas.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(60, 75);
            label5.Name = "label5";
            label5.Size = new Size(140, 20);
            label5.TabIndex = 3;
            label5.Text = "Número de personas";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHora.Location = new Point(192, 38);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(50, 20);
            lblHora.TabIndex = 2;
            lblHora.Text = "label5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(145, 38);
            label4.Name = "label4";
            label4.Size = new Size(41, 20);
            label4.TabIndex = 1;
            label4.Text = "Hora";
            // 
            // lblSala
            // 
            lblSala.AutoSize = true;
            lblSala.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSala.Location = new Point(14, 38);
            lblSala.Name = "lblSala";
            lblSala.Size = new Size(125, 20);
            lblSala.TabIndex = 0;
            lblSala.Text = "SalaSeleccionada";
            // 
            // pnlData
            // 
            pnlData.Controls.Add(dgvSalas);
            pnlData.Location = new Point(26, 182);
            pnlData.Name = "pnlData";
            pnlData.Size = new Size(742, 298);
            pnlData.TabIndex = 3;
            // 
            // dgvSalas
            // 
            dgvSalas.AllowUserToAddRows = false;
            dgvSalas.AllowUserToDeleteRows = false;
            dgvSalas.AllowUserToOrderColumns = true;
            dgvSalas.AllowUserToResizeColumns = false;
            dgvSalas.AllowUserToResizeRows = false;
            dgvSalas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSalas.BorderStyle = BorderStyle.None;
            dgvSalas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalas.Columns.AddRange(new DataGridViewColumn[] { Horario, Sala1, Sala2, Sala3 });
            dgvSalas.Dock = DockStyle.Fill;
            dgvSalas.EnableHeadersVisualStyles = false;
            dgvSalas.Location = new Point(0, 0);
            dgvSalas.Margin = new Padding(0);
            dgvSalas.MultiSelect = false;
            dgvSalas.Name = "dgvSalas";
            dgvSalas.RowHeadersVisible = false;
            dgvSalas.ScrollBars = ScrollBars.None;
            dgvSalas.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvSalas.Size = new Size(742, 298);
            dgvSalas.TabIndex = 5;
            dgvSalas.CellClick += dgvSalas_CellClick_1;
            // 
            // Horario
            // 
            Horario.HeaderText = "Horario";
            Horario.Name = "Horario";
            Horario.ReadOnly = true;
            // 
            // Sala1
            // 
            Sala1.HeaderText = "Sala 1";
            Sala1.Name = "Sala1";
            Sala1.ReadOnly = true;
            // 
            // Sala2
            // 
            Sala2.HeaderText = "Sala 2";
            Sala2.Name = "Sala2";
            Sala2.ReadOnly = true;
            // 
            // Sala3
            // 
            Sala3.HeaderText = "Sala 3";
            Sala3.Name = "Sala3";
            Sala3.ReadOnly = true;
            // 
            // FormularioPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1074, 492);
            Controls.Add(pnlData);
            Controls.Add(pnlInfoReservas);
            Controls.Add(pnlReservas);
            Controls.Add(pnlLogin);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormularioPrincipal";
            Text = "Reservas Salas";
            Load += FormularioPrincipal_Load;
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlReservas.ResumeLayout(false);
            pnlReservas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorUsuario).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorContra).EndInit();
            pnlInfoReservas.ResumeLayout(false);
            pnlInfoReservas.PerformLayout();
            pnlData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSalas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private Label label1;
        private Panel pnlReservas;
        private Button btnIniciar;
        private TextBox pwdContra;
        private TextBox txtUsuario;
        private Label label2;
        private Label lblNombre;
        private Label label3;
        private ErrorProvider errorUsuario;
        private ErrorProvider errorContra;
        private Panel pnlInfoReservas;
        private Label label6;
        private ComboBox cboPersonas;
        private Label label5;
        private Label lblHora;
        private Label label4;
        private Label lblSala;
        private Label lblDoisponibilidad;
        private CheckBox chkAgua;
        private CheckBox chkVegetal;
        private CheckBox chkJamon;
        private CheckBox chkCruasan;
        private CheckBox chkZumo;
        private CheckBox chkCafe;
        private Panel pnlData;
        private DataGridView dgvSalas;
        private DataGridViewTextBoxColumn Horario;
        private DataGridViewTextBoxColumn Sala1;
        private DataGridViewTextBoxColumn Sala2;
        private DataGridViewTextBoxColumn Sala3;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton btnCancelar;
        private FontAwesome.Sharp.IconButton btnSalir;
        private FontAwesome.Sharp.IconButton btnCerrarSesion;
        private FontAwesome.Sharp.IconButton btnReservar;
    }
}
