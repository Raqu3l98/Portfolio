
namespace PracticaSistemasVentas
{
    partial class Inicio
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
            menuOpciones = new MenuStrip();
            menuUsuarios = new FontAwesome.Sharp.IconMenuItem();
            menuAdmin = new FontAwesome.Sharp.IconMenuItem();
            subMenuCategoria = new FontAwesome.Sharp.IconMenuItem();
            subMenuProducto = new FontAwesome.Sharp.IconMenuItem();
            menuVentas = new FontAwesome.Sharp.IconMenuItem();
            menuCompras = new FontAwesome.Sharp.IconMenuItem();
            menuClientes = new FontAwesome.Sharp.IconMenuItem();
            menuProveedores = new FontAwesome.Sharp.IconMenuItem();
            menuInformes = new FontAwesome.Sharp.IconMenuItem();
            menuAcercaDe = new FontAwesome.Sharp.IconMenuItem();
            panel1 = new Panel();
            txtUsuario = new Label();
            label2 = new Label();
            label1 = new Label();
            contenedor = new Panel();
            menuOpciones.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuOpciones
            // 
            menuOpciones.AutoSize = false;
            menuOpciones.Dock = DockStyle.None;
            menuOpciones.Items.AddRange(new ToolStripItem[] { menuUsuarios, menuAdmin, menuVentas, menuCompras, menuClientes, menuProveedores, menuInformes, menuAcercaDe });
            menuOpciones.Location = new Point(0, 67);
            menuOpciones.Name = "menuOpciones";
            menuOpciones.Size = new Size(984, 73);
            menuOpciones.TabIndex = 2;
            menuOpciones.Text = "menuOpciones";
            // 
            // menuUsuarios
            // 
            menuUsuarios.AutoSize = false;
            menuUsuarios.IconChar = FontAwesome.Sharp.IconChar.UserNinja;
            menuUsuarios.IconColor = Color.Black;
            menuUsuarios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            menuUsuarios.IconSize = 50;
            menuUsuarios.ImageScaling = ToolStripItemImageScaling.None;
            menuUsuarios.Name = "menuUsuarios";
            menuUsuarios.Size = new Size(122, 69);
            menuUsuarios.Text = "Usario";
            menuUsuarios.TextImageRelation = TextImageRelation.ImageAboveText;
            menuUsuarios.Click += menuUsuarios_Click;
            // 
            // menuAdmin
            // 
            menuAdmin.AutoSize = false;
            menuAdmin.DropDownItems.AddRange(new ToolStripItem[] { subMenuCategoria, subMenuProducto });
            menuAdmin.IconChar = FontAwesome.Sharp.IconChar.Compass;
            menuAdmin.IconColor = Color.Black;
            menuAdmin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            menuAdmin.IconSize = 50;
            menuAdmin.ImageScaling = ToolStripItemImageScaling.None;
            menuAdmin.Name = "menuAdmin";
            menuAdmin.Size = new Size(122, 69);
            menuAdmin.Text = "Admin";
            menuAdmin.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // subMenuCategoria
            // 
            subMenuCategoria.IconChar = FontAwesome.Sharp.IconChar.None;
            subMenuCategoria.IconColor = Color.Black;
            subMenuCategoria.IconFont = FontAwesome.Sharp.IconFont.Auto;
            subMenuCategoria.Name = "subMenuCategoria";
            subMenuCategoria.Size = new Size(125, 22);
            subMenuCategoria.Text = "Categoria";
            subMenuCategoria.Click += subMenuCategoria_Click;
            // 
            // subMenuProducto
            // 
            subMenuProducto.IconChar = FontAwesome.Sharp.IconChar.None;
            subMenuProducto.IconColor = Color.Black;
            subMenuProducto.IconFont = FontAwesome.Sharp.IconFont.Auto;
            subMenuProducto.Name = "subMenuProducto";
            subMenuProducto.Size = new Size(125, 22);
            subMenuProducto.Text = "Producto";
            subMenuProducto.Click += subMenuProducto_Click;
            // 
            // menuVentas
            // 
            menuVentas.AutoSize = false;
            menuVentas.IconChar = FontAwesome.Sharp.IconChar.Tag;
            menuVentas.IconColor = Color.Black;
            menuVentas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            menuVentas.IconSize = 50;
            menuVentas.ImageScaling = ToolStripItemImageScaling.None;
            menuVentas.Name = "menuVentas";
            menuVentas.Size = new Size(122, 69);
            menuVentas.Text = "Ventas";
            menuVentas.TextImageRelation = TextImageRelation.ImageAboveText;
            menuVentas.Click += menuVentas_Click;
            // 
            // menuCompras
            // 
            menuCompras.AutoSize = false;
            menuCompras.IconChar = FontAwesome.Sharp.IconChar.DollyBox;
            menuCompras.IconColor = Color.Black;
            menuCompras.IconFont = FontAwesome.Sharp.IconFont.Auto;
            menuCompras.IconSize = 50;
            menuCompras.ImageScaling = ToolStripItemImageScaling.None;
            menuCompras.Name = "menuCompras";
            menuCompras.Size = new Size(122, 69);
            menuCompras.Text = "Compras";
            menuCompras.TextImageRelation = TextImageRelation.ImageAboveText;
            menuCompras.Click += menuCompras_Click;
            // 
            // menuClientes
            // 
            menuClientes.AutoSize = false;
            menuClientes.IconChar = FontAwesome.Sharp.IconChar.UserFriends;
            menuClientes.IconColor = Color.Black;
            menuClientes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            menuClientes.IconSize = 50;
            menuClientes.ImageScaling = ToolStripItemImageScaling.None;
            menuClientes.Name = "menuClientes";
            menuClientes.Size = new Size(122, 69);
            menuClientes.Text = "Clientes";
            menuClientes.TextImageRelation = TextImageRelation.ImageAboveText;
            menuClientes.Click += menuClientes_Click;
            // 
            // menuProveedores
            // 
            menuProveedores.AutoSize = false;
            menuProveedores.IconChar = FontAwesome.Sharp.IconChar.PeopleLine;
            menuProveedores.IconColor = Color.Black;
            menuProveedores.IconFont = FontAwesome.Sharp.IconFont.Auto;
            menuProveedores.IconSize = 50;
            menuProveedores.ImageScaling = ToolStripItemImageScaling.None;
            menuProveedores.Name = "menuProveedores";
            menuProveedores.Size = new Size(122, 69);
            menuProveedores.Text = "Proveedores";
            menuProveedores.TextImageRelation = TextImageRelation.ImageAboveText;
            menuProveedores.Click += menuProveedores_Click;
            // 
            // menuInformes
            // 
            menuInformes.AutoSize = false;
            menuInformes.IconChar = FontAwesome.Sharp.IconChar.ChartColumn;
            menuInformes.IconColor = Color.Black;
            menuInformes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            menuInformes.IconSize = 50;
            menuInformes.ImageScaling = ToolStripItemImageScaling.None;
            menuInformes.Name = "menuInformes";
            menuInformes.Size = new Size(122, 69);
            menuInformes.Text = "Informes";
            menuInformes.TextImageRelation = TextImageRelation.ImageAboveText;
            menuInformes.Click += menuInformes_Click;
            // 
            // menuAcercaDe
            // 
            menuAcercaDe.AutoSize = false;
            menuAcercaDe.IconChar = FontAwesome.Sharp.IconChar.Info;
            menuAcercaDe.IconColor = Color.Black;
            menuAcercaDe.IconFont = FontAwesome.Sharp.IconFont.Auto;
            menuAcercaDe.IconSize = 50;
            menuAcercaDe.ImageScaling = ToolStripItemImageScaling.None;
            menuAcercaDe.Name = "menuAcercaDe";
            menuAcercaDe.Size = new Size(122, 69);
            menuAcercaDe.Text = "Acerca de";
            menuAcercaDe.TextImageRelation = TextImageRelation.ImageAboveText;
            menuAcercaDe.Click += menuAcercaDe_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1345, 64);
            panel1.TabIndex = 3;
            // 
            // txtUsuario
            // 
            txtUsuario.AutoSize = true;
            txtUsuario.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.Location = new Point(1219, 27);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(43, 17);
            txtUsuario.TabIndex = 6;
            txtUsuario.Text = "label3";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(1163, 27);
            label2.Name = "label2";
            label2.Size = new Size(56, 17);
            label2.TabIndex = 5;
            label2.Text = "Usuario:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(29, 21);
            label1.Name = "label1";
            label1.Size = new Size(171, 25);
            label1.TabIndex = 4;
            label1.Text = "Sistema de Ventas";
            // 
            // contenedor
            // 
            contenedor.Location = new Point(12, 153);
            contenedor.Name = "contenedor";
            contenedor.Size = new Size(1302, 619);
            contenedor.TabIndex = 4;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1338, 784);
            Controls.Add(contenedor);
            Controls.Add(panel1);
            Controls.Add(menuOpciones);
            Name = "Inicio";
            StartPosition = FormStartPosition.CenterScreen;
            Load += Inicio_Load;
            menuOpciones.ResumeLayout(false);
            menuOpciones.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private MenuStrip menuOpciones;
        private FontAwesome.Sharp.IconMenuItem menuUsuarios;
        private FontAwesome.Sharp.IconMenuItem menuAdmin;
        private FontAwesome.Sharp.IconMenuItem menuVentas;
        private FontAwesome.Sharp.IconMenuItem menuCompras;
        private FontAwesome.Sharp.IconMenuItem menuClientes;
        private FontAwesome.Sharp.IconMenuItem menuProveedores;
        private FontAwesome.Sharp.IconMenuItem menuInformes;
        private FontAwesome.Sharp.IconMenuItem menuAcercaDe;
        private Panel panel1;
        private Label label1;
        private Label txtUsuario;
        private Label label2;
        private FontAwesome.Sharp.IconMenuItem subMenuCategoria;
        private FontAwesome.Sharp.IconMenuItem subMenuProducto;
        private Panel contenedor;
    }
}
