using FontAwesome.Sharp;
using System.Text;

namespace EjercicioReservaSalas
{
    public partial class FormularioPrincipal : Form
    {
        string contenidoFichero = System.Text.Encoding.UTF8.GetString(Properties.Resources.credenciales);
        List<string> horas = new List<string>();
        Dictionary<string, double> preciosBebidas = new Dictionary<string, double>()
        {
            {"Agua", 0.5 },
            {"Cafe", 1.0 },
            {"Zumo",1.5 }
        };
        Dictionary<string, double> preciosComida = new Dictionary<string, double>()
        {
            {"Cruasan", 1.0 },
            {"Jamon", 1.5 },
            {"Vegetal",2.0 }
        };

        public FormularioPrincipal()
        {
            InitializeComponent();
            pnlData.Visible = false;
            pnlReservas.Visible = false;
            pnlInfoReservas.Visible = false;
            iconButton1.BackColor = ColorTranslator.FromHtml("#666B98");
            iconButton1.ForeColor = Color.White;
            btnCancelar.BackColor = ColorTranslator.FromHtml("#AB5C46");
            btnCancelar.ForeColor = Color.White;
            btnSalir.BackColor = ColorTranslator.FromHtml("#AB5C46");
            btnSalir.ForeColor = Color.White;
            btnCerrarSesion.BackColor = ColorTranslator.FromHtml("#AB5C46");
            btnCerrarSesion.ForeColor = Color.White;
            btnReservar.BackColor = ColorTranslator.FromHtml("#666B98");
            btnReservar.ForeColor = Color.White;
            dgvSalas.RowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F4F1DE");
            dgvSalas.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F4F1DE");
        }


        private void iconButton1_Click(object sender, EventArgs e)
        {


            if (ValidarUsuario())
            {
                errorUsuario.Clear();
                if (ValidarContra())
                {
                    errorContra.Clear();
                    if (ValidarUsuarioContra())
                    {
                        lblNombre.Text = txtUsuario.Text;
                        LimpiarLogin();
                        pnlLogin.Visible = false;
                        pnlReservas.Visible = true;
                        pnlData.Visible = true;
                    }
                }
                else
                {
                    errorContra.SetError(pwdContra, "Contraseña incorrecta");
                }

            }
            else
            {
                errorUsuario.SetError(txtUsuario, "Usuario incorrecto");
            }
        }


        private void LimpiarLogin()
        {
            txtUsuario.Clear();
            pwdContra.Clear();
        }

        private bool ValidarUsuarioContra()
        {
            string[] partesFichero = contenidoFichero.Split(';');
            string contra = pwdContra.Text.Trim();
            string usuario = txtUsuario.Text.Trim();
            for (int i = 0; i < partesFichero.Length - 1; i += 2)
            {
                string usuarioArchivo = partesFichero[i];
                string contraUsuario = partesFichero[i + 1];
                if (usuarioArchivo == usuario && contraUsuario == contra)
                {
                    return true;
                }
            }
            return false;
        }

        private bool ValidarContra()
        {
            string[] partesFichero = contenidoFichero.Split(';');
            string contra = pwdContra.Text.Trim();
            foreach (string parte in partesFichero)
            {
                if (contra == parte)
                {
                    return true;
                }                
            }
            return false;
        }

        private bool ValidarUsuario()
        {
            string[] partesFichero = contenidoFichero.Split(';');
            string usuario = txtUsuario.Text.Trim();

            foreach (string parte in partesFichero)
            {
                if (usuario == parte)
                {
                    return true;
                }
            }
            return false;

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarLogin();
        }

        private void FormularioPrincipal_Load(object sender, EventArgs e)
        {
            cargarHoras();

        }



        private void cargarHoras()
        {
            for (int hora = 8; hora <= 16; hora++)
            {
                string horasFormato = $"{hora:00}:00";
                horas.Add(horasFormato);
                string sala1 = "Disponible";
                string sala2 = "Disponible";
                string sala3 = "Disponible";
                if (hora >= 13 && hora < 16)
                {
                    sala3 = "COMEDOR";
                }
                dgvSalas.Rows.Add(horasFormato, sala1, sala2, sala3);
                ConfigurarColores();
            }
        }

        private void ConfigurarColores()
        {
            foreach (DataGridViewRow fila in dgvSalas.Rows)
            {
                for (int columna = 1; columna < dgvSalas.Columns.Count; columna++)
                {
                    DataGridViewCell celda = fila.Cells[columna];
                    if (celda.Value != null && celda.Value.ToString() == "Disponible")
                    {
                        celda.Style.BackColor = ColorTranslator.FromHtml("#81b29a");
                        celda.Style.ForeColor = Color.White;
                    }
                    else if (celda.Value != null && celda.Value.ToString() == "No Disponible")
                    {
                        celda.Style.BackColor = ColorTranslator.FromHtml("#e07a5f");
                        celda.Style.ForeColor = Color.White;
                    }
                    else if (celda.Value != null && celda.Value.ToString() == "COMEDOR")
                    {
                        celda.Style.BackColor = ColorTranslator.FromHtml("#f2cc8f");
                        celda.Style.ForeColor = Color.White;
                    }
                }
            }
        }


        private void configurarPersonas(string sala)
        {
            cboPersonas.Items.Clear();
            int maxPersonas = 0;
            if (sala == "Sala 1")
            {
                maxPersonas = 8;
            }
            else if (sala == "Sala 2")
            {
                maxPersonas = 10;
            }
            else if (sala == "Sala 3")
            {
                maxPersonas = 20;
            }
            for (int personas = 1; personas <= maxPersonas; personas++)
            {
                cboPersonas.Items.Add(personas.ToString() + " persona(s)");
            }
            cboPersonas.SelectedIndex = 0;
        }
      

        private void LimpiarPanelInfo()
        {
            pnlInfoReservas.Visible = false;
            lblHora.Text = string.Empty;
            lblSala.Text = string.Empty;
            lblDoisponibilidad.Text = string.Empty;
            LimpiarCheckBox();
            cboPersonas.Items.Clear();
        }

        private void LimpiarCheckBox()
        {
            chkAgua.Checked = false;
            chkCafe.Checked = false;
            chkZumo.Checked = false;
            chkCruasan.Checked = false;
            chkJamon.Checked = false;
            chkVegetal.Checked = false;
        }

        private void cambiarInfoCelda()
        {
            string horaSeleccionada = lblHora.Text;
            string salaSeleccionada = lblSala.Text;
            int fila = -1;
            for (int pos = 0; pos < dgvSalas.Rows.Count; pos++)
            {
                if (dgvSalas.Rows[pos].Cells[0].Value.ToString() == horaSeleccionada)
                {
                    fila = pos;
                }
            }
            int columna = -1;
            for (int posCol = 0; posCol < dgvSalas.Columns.Count; posCol++)
            {
                if (dgvSalas.Columns[posCol].HeaderText == salaSeleccionada)
                {
                    columna = posCol;
                }
            }
            if (fila != -1 && columna != -1)
            {
                dgvSalas.Rows[fila].Cells[columna].Value = "No Disponible";
                ConfigurarColores();
            }
        }

        private bool validarPrecios(int personas, out string bebida, out string comida)
        {
            bebida = null;
            comida = null;
            if (chkAgua.Checked)
            {
                bebida = "Agua";
            }
            else if (chkCafe.Checked)
            {
                bebida = "Cafe";
            }
            else if (chkZumo.Checked)
            {
                bebida = "Zumo";
            }
            if (chkCruasan.Checked)
            {
                comida = "Cruasan";
            }
            else if (chkJamon.Checked)
            {
                comida = "Jamon";
            }
            else if (chkVegetal.Checked)
            {
                comida = "Vegetal";
            }

            double precioBebida = bebida != null ? preciosBebidas[bebida] : 0;
            double precioComida = comida != null ? preciosComida[comida] : 0;
            double total = (precioBebida + precioComida) * personas;
            return total <= personas * 2.5;
        }

        private void chkAgua_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAgua.Checked)
            {
                chkCafe.Checked = false;
                chkZumo.Checked = false;
            }
        }

        private void chkCafe_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCafe.Checked)
            {
                chkAgua.Checked = false;
                chkZumo.Checked = false;
            }
        }
        private void chkCruasan_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCruasan.Checked)
            {
                chkJamon.Checked = false;
                chkVegetal.Checked = false;
            }

        }

        private void chkJamon_CheckedChanged(object sender, EventArgs e)
        {
            if (chkJamon.Checked)
            {
                chkCruasan.Checked = false;
                chkVegetal.Checked = false;
            }

        }

        private void chkVegetal_CheckedChanged(object sender, EventArgs e)
        {
            if (chkVegetal.Checked)
            {
                chkCruasan.Checked = false;
                chkJamon.Checked = false;
            }

        }



        private void btnCerrarSesion_Click_1(object sender, EventArgs e)
        {
            pnlLogin.Visible = true;
            pnlData.Visible = false;
            pnlReservas.Visible = false;
            pnlInfoReservas.Visible = false;
        }

        private void dgvSalas_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.ColumnIndex > 0)
            {
                var celda = dgvSalas.Rows[e.RowIndex].Cells[e.ColumnIndex];
                pnlInfoReservas.Visible = true;
                if (celda.Value != null && celda.Value.ToString() == "No Disponible")
                {
                    MessageBox.Show("La sala seleccionada no está disponble para reservar en ese horario", "Sala No Disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboPersonas.Items.Clear();
                    string hora = dgvSalas.Rows[e.RowIndex].Cells[0].Value.ToString();
                    string sala = dgvSalas.Columns[e.ColumnIndex].HeaderText;
                    lblHora.Text = hora;
                    lblSala.Text = sala;
                    lblDoisponibilidad.Text = "NO DISPONIBLE";

                }
                else if (celda.Value != null && celda.Value.ToString() == "COMEDOR")
                {
                    MessageBox.Show("La sala 3  no está disponble para reservar en ese horario ya que es el comedor", "Sala 3 Comedor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboPersonas.Items.Clear();
                    string hora = dgvSalas.Rows[e.RowIndex].Cells[0].Value.ToString();
                    string sala = dgvSalas.Columns[e.ColumnIndex].HeaderText;
                    lblHora.Text = hora;
                    lblSala.Text = sala;
                    if (sala == "Sala 3" && (hora == "13:00" || hora == "14:00" || hora == "15:00"))
                    {
                        lblDoisponibilidad.Text = "COMEDOR";
                    }
                }
                else
                {
                    string hora = dgvSalas.Rows[e.RowIndex].Cells[0].Value.ToString();
                    string sala = dgvSalas.Columns[e.ColumnIndex].HeaderText;
                    lblHora.Text = hora;
                    lblSala.Text = sala;
                    lblDoisponibilidad.Text = "DISPONIBLE";
                    configurarPersonas(sala);
                }

            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnReservar_Click_1(object sender, EventArgs e)
        {
            string textoComboBox = cboPersonas.SelectedItem.ToString();
            int personas = Convert.ToInt32(textoComboBox.Split(' ')[0]);
            if (!validarPrecios(personas, out string bebida, out string comida))
            {
                MessageBox.Show("Se ha excedido el presupuesto de bebida y comida por persona", "Presuspesto excedido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Reserva realizada con éxito", "Reserva realizada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cambiarInfoCelda();
                LimpiarPanelInfo();

            }
        }
    }
}
