namespace Presentacion
{
    partial class Inicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inicio));
            panel1 = new Panel();
            btnCerrarSesion = new FontAwesome.Sharp.IconButton();
            lblUsuario = new Label();
            label2 = new Label();
            label1 = new Label();
            menuStrip2 = new MenuStrip();
            mnuResidentes = new FontAwesome.Sharp.IconMenuItem();
            mnuPrescripciones = new FontAwesome.Sharp.IconMenuItem();
            btnFormulario = new FontAwesome.Sharp.IconMenuItem();
            pnlFormularios = new Panel();
            panel1.SuspendLayout();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(btnCerrarSesion);
            panel1.Controls.Add(lblUsuario);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1535, 64);
            panel1.TabIndex = 0;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.IndianRed;
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCerrarSesion.IconChar = FontAwesome.Sharp.IconChar.DoorClosed;
            btnCerrarSesion.IconColor = Color.Black;
            btnCerrarSesion.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnCerrarSesion.IconSize = 30;
            btnCerrarSesion.Location = new Point(1381, 6);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(142, 55);
            btnCerrarSesion.TabIndex = 7;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(110, 40);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(0, 21);
            lblUsuario.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 40);
            label2.Name = "label2";
            label2.Size = new Size(90, 21);
            label2.TabIndex = 1;
            label2.Text = "Bienvenido,";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 10);
            label1.Name = "label1";
            label1.Size = new Size(264, 30);
            label1.TabIndex = 0;
            label1.Text = "Gestión de prescripciones";
            // 
            // menuStrip2
            // 
            menuStrip2.Dock = DockStyle.None;
            menuStrip2.Items.AddRange(new ToolStripItem[] { mnuResidentes, mnuPrescripciones, btnFormulario });
            menuStrip2.Location = new Point(1, 93);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(260, 73);
            menuStrip2.TabIndex = 2;
            menuStrip2.Text = "menuStrip2";
            // 
            // mnuResidentes
            // 
            mnuResidentes.IconChar = FontAwesome.Sharp.IconChar.UserFriends;
            mnuResidentes.IconColor = Color.Black;
            mnuResidentes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            mnuResidentes.IconSize = 50;
            mnuResidentes.ImageScaling = ToolStripItemImageScaling.None;
            mnuResidentes.Name = "mnuResidentes";
            mnuResidentes.Size = new Size(75, 69);
            mnuResidentes.Text = "Residentes";
            mnuResidentes.TextImageRelation = TextImageRelation.ImageAboveText;
            mnuResidentes.Click += mnuResidentes_Click;
            // 
            // mnuPrescripciones
            // 
            mnuPrescripciones.IconChar = FontAwesome.Sharp.IconChar.Capsules;
            mnuPrescripciones.IconColor = Color.Black;
            mnuPrescripciones.IconFont = FontAwesome.Sharp.IconFont.Auto;
            mnuPrescripciones.IconSize = 50;
            mnuPrescripciones.ImageScaling = ToolStripItemImageScaling.None;
            mnuPrescripciones.Name = "mnuPrescripciones";
            mnuPrescripciones.Size = new Size(95, 69);
            mnuPrescripciones.Text = "Prescripciones";
            mnuPrescripciones.TextImageRelation = TextImageRelation.ImageAboveText;
            mnuPrescripciones.Click += mnuPrescripciones_Click;
            // 
            // btnFormulario
            // 
            btnFormulario.IconChar = FontAwesome.Sharp.IconChar.File;
            btnFormulario.IconColor = Color.Black;
            btnFormulario.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnFormulario.IconSize = 50;
            btnFormulario.ImageScaling = ToolStripItemImageScaling.None;
            btnFormulario.Name = "btnFormulario";
            btnFormulario.Size = new Size(82, 69);
            btnFormulario.Text = "Formularios";
            btnFormulario.TextImageRelation = TextImageRelation.ImageAboveText;
            btnFormulario.Click += btnFormulario_Click;
            // 
            // pnlFormularios
            // 
            pnlFormularios.Location = new Point(1, 169);
            pnlFormularios.Name = "pnlFormularios";
            pnlFormularios.Size = new Size(1534, 649);
            pnlFormularios.TabIndex = 3;
            pnlFormularios.Paint += pnlFormularios_Paint;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1535, 816);
            Controls.Add(pnlFormularios);
            Controls.Add(panel1);
            Controls.Add(menuStrip2);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip2;
            Name = "Inicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio";
            Load += Inicio_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label lblUsuario;
        private Label label2;
        private MenuStrip menuStrip2;
        private FontAwesome.Sharp.IconMenuItem mnuResidentes;
        private FontAwesome.Sharp.IconMenuItem mnuPrescripciones;
        private Panel pnlFormularios;
        private FontAwesome.Sharp.IconButton btnCerrarSesion;
        private FontAwesome.Sharp.IconMenuItem btnFormulario;
    }
}