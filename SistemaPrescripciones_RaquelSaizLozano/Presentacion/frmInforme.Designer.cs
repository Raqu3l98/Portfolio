namespace Prescripciones_RaquelSaiz
{
    partial class frmInforme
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
            label1 = new Label();
            lstPsiblesResi = new ListBox();
            lstPosiblesPres = new ListBox();
            label4 = new Label();
            lstSeleccResi = new ListBox();
            lstSeleccPres = new ListBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btnAnnadirResi = new Button();
            btnQuitarResi = new Button();
            btnAnnadirPres = new Button();
            btnQuitarPres = new Button();
            btnAnnadirTodos = new FontAwesome.Sharp.IconButton();
            btnQuitarTodos = new FontAwesome.Sharp.IconButton();
            btnExcel = new FontAwesome.Sharp.IconButton();
            btnPDF = new FontAwesome.Sharp.IconButton();
            panel1 = new Panel();
            label2 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(480, 115);
            label1.Name = "label1";
            label1.Size = new Size(98, 25);
            label1.TabIndex = 0;
            label1.Text = "Residentes";
            // 
            // lstPsiblesResi
            // 
            lstPsiblesResi.FormattingEnabled = true;
            lstPsiblesResi.ItemHeight = 15;
            lstPsiblesResi.Location = new Point(233, 143);
            lstPsiblesResi.Name = "lstPsiblesResi";
            lstPsiblesResi.Size = new Size(237, 124);
            lstPsiblesResi.TabIndex = 3;
            // 
            // lstPosiblesPres
            // 
            lstPosiblesPres.FormattingEnabled = true;
            lstPosiblesPres.ItemHeight = 15;
            lstPosiblesPres.Location = new Point(233, 320);
            lstPosiblesPres.Name = "lstPosiblesPres";
            lstPosiblesPres.Size = new Size(237, 124);
            lstPosiblesPres.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(469, 289);
            label4.Name = "label4";
            label4.Size = new Size(128, 25);
            label4.TabIndex = 5;
            label4.Text = "Prescripciones";
            // 
            // lstSeleccResi
            // 
            lstSeleccResi.FormattingEnabled = true;
            lstSeleccResi.ItemHeight = 15;
            lstSeleccResi.Location = new Point(615, 143);
            lstSeleccResi.Name = "lstSeleccResi";
            lstSeleccResi.Size = new Size(237, 124);
            lstSeleccResi.TabIndex = 6;
            // 
            // lstSeleccPres
            // 
            lstSeleccPres.FormattingEnabled = true;
            lstSeleccPres.ItemHeight = 15;
            lstSeleccPres.Location = new Point(615, 320);
            lstSeleccPres.Name = "lstSeleccPres";
            lstSeleccPres.Size = new Size(237, 124);
            lstSeleccPres.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(258, 123);
            label5.Name = "label5";
            label5.Size = new Size(109, 17);
            label5.TabIndex = 8;
            label5.Text = "Campos posibles";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(258, 297);
            label6.Name = "label6";
            label6.Size = new Size(109, 17);
            label6.TabIndex = 9;
            label6.Text = "Campos posibles";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(640, 123);
            label7.Name = "label7";
            label7.Size = new Size(142, 17);
            label7.TabIndex = 10;
            label7.Text = "Campos seleccionados";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(627, 300);
            label8.Name = "label8";
            label8.Size = new Size(142, 17);
            label8.TabIndex = 11;
            label8.Text = "Campos seleccionados";
            // 
            // btnAnnadirResi
            // 
            btnAnnadirResi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnnadirResi.Location = new Point(497, 166);
            btnAnnadirResi.Name = "btnAnnadirResi";
            btnAnnadirResi.Size = new Size(67, 28);
            btnAnnadirResi.TabIndex = 12;
            btnAnnadirResi.Text = ">";
            btnAnnadirResi.UseVisualStyleBackColor = true;
            btnAnnadirResi.Click += btnAnnadirResi_Click;
            // 
            // btnQuitarResi
            // 
            btnQuitarResi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuitarResi.Location = new Point(497, 200);
            btnQuitarResi.Name = "btnQuitarResi";
            btnQuitarResi.Size = new Size(67, 28);
            btnQuitarResi.TabIndex = 13;
            btnQuitarResi.Text = "<";
            btnQuitarResi.UseVisualStyleBackColor = true;
            btnQuitarResi.Click += btnQuitarResi_Click;
            // 
            // btnAnnadirPres
            // 
            btnAnnadirPres.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnnadirPres.Location = new Point(497, 336);
            btnAnnadirPres.Name = "btnAnnadirPres";
            btnAnnadirPres.Size = new Size(67, 28);
            btnAnnadirPres.TabIndex = 14;
            btnAnnadirPres.Text = ">";
            btnAnnadirPres.UseVisualStyleBackColor = true;
            btnAnnadirPres.Click += btnAnnadirPres_Click;
            // 
            // btnQuitarPres
            // 
            btnQuitarPres.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuitarPres.Location = new Point(497, 370);
            btnQuitarPres.Name = "btnQuitarPres";
            btnQuitarPres.Size = new Size(67, 28);
            btnQuitarPres.TabIndex = 15;
            btnQuitarPres.Text = "<";
            btnQuitarPres.UseVisualStyleBackColor = true;
            btnQuitarPres.Click += btnQuitarPres_Click;
            // 
            // btnAnnadirTodos
            // 
            btnAnnadirTodos.FlatStyle = FlatStyle.Flat;
            btnAnnadirTodos.IconChar = FontAwesome.Sharp.IconChar.PlusSquare;
            btnAnnadirTodos.IconColor = Color.Black;
            btnAnnadirTodos.IconFont = FontAwesome.Sharp.IconFont.Solid;
            btnAnnadirTodos.IconSize = 32;
            btnAnnadirTodos.Location = new Point(273, 450);
            btnAnnadirTodos.Name = "btnAnnadirTodos";
            btnAnnadirTodos.Size = new Size(138, 37);
            btnAnnadirTodos.TabIndex = 16;
            btnAnnadirTodos.Text = "Añadir todos";
            btnAnnadirTodos.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAnnadirTodos.UseVisualStyleBackColor = true;
            btnAnnadirTodos.Click += btnAnnadirTodos_Click;
            // 
            // btnQuitarTodos
            // 
            btnQuitarTodos.FlatStyle = FlatStyle.Flat;
            btnQuitarTodos.IconChar = FontAwesome.Sharp.IconChar.MinusCircle;
            btnQuitarTodos.IconColor = Color.Black;
            btnQuitarTodos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnQuitarTodos.IconSize = 32;
            btnQuitarTodos.Location = new Point(654, 450);
            btnQuitarTodos.Name = "btnQuitarTodos";
            btnQuitarTodos.Size = new Size(138, 37);
            btnQuitarTodos.TabIndex = 17;
            btnQuitarTodos.Text = "Quitar todos";
            btnQuitarTodos.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuitarTodos.UseVisualStyleBackColor = true;
            btnQuitarTodos.Click += btnQuitarTodos_Click;
            // 
            // btnExcel
            // 
            btnExcel.FlatStyle = FlatStyle.Flat;
            btnExcel.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            btnExcel.IconColor = Color.Black;
            btnExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExcel.IconSize = 36;
            btnExcel.Location = new Point(374, 515);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(149, 40);
            btnExcel.TabIndex = 18;
            btnExcel.Text = "Generar Excel";
            btnExcel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPDF
            // 
            btnPDF.FlatStyle = FlatStyle.Flat;
            btnPDF.IconChar = FontAwesome.Sharp.IconChar.FilePdf;
            btnPDF.IconColor = Color.Black;
            btnPDF.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPDF.IconSize = 36;
            btnPDF.Location = new Point(569, 515);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(149, 40);
            btnPDF.TabIndex = 19;
            btnPDF.Text = "Generar Pdf";
            btnPDF.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPDF.UseVisualStyleBackColor = true;
            btnPDF.Click += iconButton1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1126, 76);
            panel1.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(505, 9);
            label2.Name = "label2";
            label2.Size = new Size(92, 30);
            label2.TabIndex = 1;
            label2.Text = "Informe";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(329, 39);
            label3.Name = "label3";
            label3.Size = new Size(440, 25);
            label3.TabIndex = 2;
            label3.Text = "Elija los campos que quiera que salgan en el informe";
            // 
            // frmInforme
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1126, 612);
            Controls.Add(btnPDF);
            Controls.Add(btnExcel);
            Controls.Add(btnQuitarTodos);
            Controls.Add(btnAnnadirTodos);
            Controls.Add(btnQuitarPres);
            Controls.Add(btnAnnadirPres);
            Controls.Add(btnQuitarResi);
            Controls.Add(btnAnnadirResi);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(lstSeleccPres);
            Controls.Add(lstSeleccResi);
            Controls.Add(label4);
            Controls.Add(lstPosiblesPres);
            Controls.Add(lstPsiblesResi);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "frmInforme";
            Text = "frmInforme";
            Load += frmInforme_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lstPsiblesResi;
        private ListBox lstPosiblesPres;
        private Label label4;
        private ListBox lstSeleccResi;
        private ListBox lstSeleccPres;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button btnAnnadirResi;
        private Button btnQuitarResi;
        private Button btnAnnadirPres;
        private Button btnQuitarPres;
        private FontAwesome.Sharp.IconButton btnAnnadirTodos;
        private FontAwesome.Sharp.IconButton btnQuitarTodos;
        private FontAwesome.Sharp.IconButton btnExcel;
        private FontAwesome.Sharp.IconButton btnPDF;
        private Panel panel1;
        private Label label2;
        private Label label3;
    }
}