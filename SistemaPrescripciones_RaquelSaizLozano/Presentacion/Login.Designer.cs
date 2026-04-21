namespace Presentacion
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            label3 = new Label();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            label1 = new Label();
            label2 = new Label();
            txtUsuario = new TextBox();
            pwdContra = new TextBox();
            btnSalir = new FontAwesome.Sharp.IconButton();
            btnIniciar = new FontAwesome.Sharp.IconButton();
            btnCancelar = new FontAwesome.Sharp.IconButton();
            errorProviderUsuario = new ErrorProvider(components);
            errorProviderContra = new ErrorProvider(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderUsuario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderContra).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Aquamarine;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(iconPictureBox1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(293, 295);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Prescripciones_RaquelSaiz.Properties.Resources.EstrellaCercanaMuerte;
            pictureBox1.Location = new Point(39, 38);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(196, 206);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(9, 5);
            label4.Name = "label4";
            label4.Size = new Size(281, 30);
            label4.TabIndex = 2;
            label4.Text = "Estrella cercana a la Muerte";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 247);
            label3.Name = "label3";
            label3.Size = new Size(264, 30);
            label3.TabIndex = 1;
            label3.Text = "Gestión de prescripciones";
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.BackColor = Color.Aquamarine;
            iconPictureBox1.ForeColor = SystemColors.ControlText;
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.Pills;
            iconPictureBox1.IconColor = SystemColors.ControlText;
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 170;
            iconPictureBox1.Location = new Point(39, 57);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(176, 170);
            iconPictureBox1.TabIndex = 0;
            iconPictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(332, 38);
            label1.Name = "label1";
            label1.Size = new Size(88, 30);
            label1.TabIndex = 1;
            label1.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(332, 115);
            label2.Name = "label2";
            label2.Size = new Size(123, 30);
            label2.TabIndex = 2;
            label2.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(332, 71);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Introduza su usuario...";
            txtUsuario.Size = new Size(298, 35);
            txtUsuario.TabIndex = 3;
            // 
            // pwdContra
            // 
            pwdContra.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pwdContra.Location = new Point(332, 148);
            pwdContra.Name = "pwdContra";
            pwdContra.PasswordChar = '*';
            pwdContra.PlaceholderText = "Introduzca su contraseña...";
            pwdContra.Size = new Size(298, 35);
            pwdContra.TabIndex = 4;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.IndianRed;
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.IconChar = FontAwesome.Sharp.IconChar.X;
            btnSalir.IconColor = Color.Black;
            btnSalir.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnSalir.IconSize = 30;
            btnSalir.Location = new Point(634, 12);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(84, 55);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.LightSkyBlue;
            btnIniciar.Cursor = Cursors.Hand;
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnIniciar.IconChar = FontAwesome.Sharp.IconChar.DoorOpen;
            btnIniciar.IconColor = Color.Black;
            btnIniciar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnIniciar.Location = new Point(318, 204);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(181, 56);
            btnIniciar.TabIndex = 6;
            btnIniciar.Text = "Iniciar sesión";
            btnIniciar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.IndianRed;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelar.IconChar = FontAwesome.Sharp.IconChar.X;
            btnCancelar.IconColor = Color.Black;
            btnCancelar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnCancelar.Location = new Point(537, 204);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(181, 56);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // errorProviderUsuario
            // 
            errorProviderUsuario.ContainerControl = this;
            // 
            // errorProviderContra
            // 
            errorProviderContra.ContainerControl = this;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(730, 292);
            Controls.Add(btnCancelar);
            Controls.Add(btnIniciar);
            Controls.Add(btnSalir);
            Controls.Add(pwdContra);
            Controls.Add(txtUsuario);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += Login_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderUsuario).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderContra).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private Label label1;
        private Label label2;
        private TextBox txtUsuario;
        private Label label3;
        private TextBox pwdContra;
        private FontAwesome.Sharp.IconButton btnSalir;
        private FontAwesome.Sharp.IconButton btnIniciar;
        private FontAwesome.Sharp.IconButton btnCancelar;
        private ErrorProvider errorProviderUsuario;
        private ErrorProvider errorProviderContra;
        private Label label4;
        private PictureBox pictureBox1;
    }
}
