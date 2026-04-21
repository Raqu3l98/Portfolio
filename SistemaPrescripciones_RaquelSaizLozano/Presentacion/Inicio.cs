using EntidadPrescripciones;
using FontAwesome.Sharp;
using Prescripciones_RaquelSaiz;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class Inicio : Form
    {
        public static Usuario usuarioActual;
        private static IconMenuItem MenuActivo = null;
        private static Form FormularioActivo = null;

        //Constructor que recibe el usuario logueado y muestra el nombre de dicho usuario en el label correspondiente
        public Inicio(Usuario usuLogueado)
        {
            usuarioActual = usuLogueado;
            InitializeComponent();
            lblUsuario.Text = usuarioActual.nombre;
        }

        //Vuelve a la ventana de Login
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Login form = new Login();
            this.Hide();
            form.Show();
        }
        //Abro un formualrio en el panel de formularios, en el caso de que haya ya un formulario en pantalla se cierra dicho formulario para mostrar el nuevo
        void AbrirFormulario(IconMenuItem menu, Form formulario)
        {
            if (MenuActivo != null) //Si hay un botón seleccionado en este momento se le quita el color de reasaltado al botón
            {
                MenuActivo.BackColor = Color.White;
            }
            //Resalto el botón con el color correspondiente
            menu.BackColor = Color.Silver;
            MenuActivo = menu;
            if (FormularioActivo != null) //Si ya hay un formulario en pantalla se cierra para mostrar el nuevo
            {
                FormularioActivo.Close();
            }
            FormularioActivo = formulario;
            formulario.TopLevel = false;
            //Quito los bordes del formulario
            formulario.FormBorderStyle = FormBorderStyle.None;
            //Hago que el formualrio ocupe todo el espacio del panel
            formulario.Dock = DockStyle.Fill;
            formulario.BackColor = Color.White;
            //Agrego el formulario al panel y lo muestro en diicho panel
            pnlFormularios.Controls.Add(formulario);
            formulario.Show();

        }

        //Abre el formulario de residentes
        private void mnuResidentes_Click(object sender, EventArgs e)
        {
            AbrirFormulario((IconMenuItem)sender, new frmResidentes());
        }
        //Abre el formulario de prescripciones
        private void mnuPrescripciones_Click(object sender, EventArgs e)
        {
            AbrirFormulario((IconMenuItem)sender, new frmPrescripciones());
        }

        private void Inicio_Load(object sender, EventArgs e)
        {            
            btnCerrarSesion.BackColor = Colores.colorBotonRojo;
            panel1.BackColor = Colores.colorPrincipal;
        }

        private void btnFormulario_Click(object sender, EventArgs e)
        {
            AbrirFormulario((IconMenuItem)sender, new frmInforme());
        }

        private void pnlFormularios_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
