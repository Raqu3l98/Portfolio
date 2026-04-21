using DatosPrescripciones;
using EntidadPrescripciones;
using NegocioPrescripciones;

namespace Presentacion
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        //Valido las credenciales del usuario y abro el formulario principal en el caso de pasar dichas validaciones
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            //Limpio por si hay errores previos
            errorProviderContra.Clear();
            errorProviderUsuario.Clear();
            if (string.IsNullOrEmpty(txtUsuario.Text)) //Valido si en el campo de usuario se ha escrito algo
            {
                MessageBox.Show("Introduzca un usuario", "Sin Usuario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
            }
            if (string.IsNullOrEmpty(pwdContra.Text)) // Valido si en el campo de contraseña se ha escrito algo
            {
                MessageBox.Show("Introduzca una contraseña", "Sin Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                pwdContra.Focus();
            }
            //Busco un usuario sin lamba
            List<Usuario> TEST = new CD_Usuario().Listar();
            bool usuarioExiste = false; //El usuario existe en la base de datos?
            bool contraCorrecta = false; //La contraseña coincide?
            foreach (var u in TEST)
            {
                string alias = u.alias;
                string clave = u.clave;
                if (txtUsuario.Text.Trim().Equals(alias)) //El valor del campo de texto de usuario coincide con algún alias de la base de datos?
                {
                    usuarioExiste = true; //He encontrado al usuario
                    if (pwdContra.Text.Trim().Equals(clave)) //La contraseña coincide para ese usuario?
                    {
                        contraCorrecta = true; //Contraseña correcta
                        Inicio form = new Inicio(u); //Paso el usuario que se ha logueado a la siguiente ventana
                        form.Show();
                        this.Hide();
                    }
                }
            }
            if (!usuarioExiste) //El valor introducido de usuario no existe con ningún registro de la base de datos
            {
                errorProviderUsuario.SetError(txtUsuario, "El usuario no existe");
                txtUsuario.Focus();
            }
            else if (!contraCorrecta) //la contraseña introducida no coincide con el usuario introducido
            {
                errorProviderContra.SetError(pwdContra, "Contraseña incorrecta");
                pwdContra.Clear();
                pwdContra.Focus();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            limpiarLogin();
        }

        //Reinicio los campos y los error provider del login
        private void limpiarLogin()
        {
            errorProviderContra.Clear();
            errorProviderUsuario.Clear();
            txtUsuario.Clear();
            pwdContra.Clear();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Colores.colorPrincipal;
            btnCancelar.BackColor=Colores.colorBotonRojo;
            btnSalir.BackColor = Colores.colorBotonRojo;
            btnIniciar.BackColor=Colores.colorBotonAzul;
        }
    }
}
