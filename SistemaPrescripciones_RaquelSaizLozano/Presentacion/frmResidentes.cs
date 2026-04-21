using EntidadPrescripciones;
using FontAwesome.Sharp;
using NegocioPrescripciones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;

namespace Presentacion
{
    public partial class frmResidentes : Form
    {
        public frmResidentes()
        {
            InitializeComponent();
        }

        private void frmResidentes_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Colores.colorPrincipal;
            panel2.BackColor = Colores.colorSecundario;
            btnBuscar.BackColor = Colores.colorBotonAzul;
            btnCrear.BackColor = Colores.colorBotonVerde;
            btnEliminar.BackColor = Colores.colorBotonRojo;
            btnGuardar.BackColor = Colores.colorBotonAzul;
            btnLimpiarInfo.BackColor = Colores.colorBotonAmarillo;
            btnLimpiarBusqueda.BackColor = Colores.colorBotonAmarillo;
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            if (Inicio.usuarioActual.idRol == 1)
            {
                btnCrear.Visible = true;
                btnEliminar.Visible = true;
                btnGuardar.Visible = true;
                btnLimpiarInfo.Visible = true;
            }
            else
            {
                //Quito los botones de acciones de crear/editar/eliminar residentes para los demas roles
                btnCrear.Visible = false;
                btnEliminar.Visible = false;
                btnGuardar.Visible = false;
                btnLimpiarInfo.Visible = true;
                //Bloqueo los campos para que solo se pueda consultar la información de un residente
                txtApellido1.ReadOnly = true;
                txtApellido2.ReadOnly = true;
                txtDni.ReadOnly = true;
                txtHabitacion.ReadOnly = true;
                txtMotivo.ReadOnly = true;
                txtNombre.ReadOnly = true;
                txtidModif.ReadOnly = true;
                dateEntrada.Enabled = false;
                dateSalida.Enabled = false;
                dateModif.Enabled = false;
                cmbEstado.Enabled = false;
            }
            CN_Residente residentes = new CN_Residente();
            dtgvResi.AutoGenerateColumns = false; //desactivo la autogeneracion de columnas al llamar al metodo de la base de datos
            dtgvResi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dtgvResi.DataSource = residentes.Listar();
            cmbFiltro.Items.Clear();
            cmbFiltro.Items.Add("idResidente");
            cmbFiltro.Items.Add("Nombre");
            cmbFiltro.Items.Add("Apellido1");
            cmbFiltro.Items.Add("Apellido2");
            cmbFiltro.Items.Add("NumeroHabitacion");
            cmbFiltro.Items.Add("Estado");
            cmbFiltro.SelectedIndex = 0;
        }

        private void dtgvResi_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            //Se ejecuta por cada celda del DataGridView excepto la cabecera
            //Si no hay usuarios finaliza
            if (e.RowIndex < 0)
            {
                return;
            }
            //Comprueba si la columna es la columna 0, donde se dibuja el icono:
            if (e.ColumnIndex == 0)
            {                
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                // Definimos el tamaño deseado del icono
                int iconWidth = 28;
                int iconHeight = 28;
                // Calculamos posición para centrarlo en la celda
                int x = e.CellBounds.Left + (e.CellBounds.Width - iconWidth) / 2;
                int y = e.CellBounds.Top + (e.CellBounds.Height - iconHeight) / 2;
                // Dibujamos la imagen redimensionada
                e.Graphics.DrawImage(Prescripciones_RaquelSaiz.Properties.Resources.usuario, new Rectangle(x, y, iconWidth, iconHeight));

                //Para indicar que se ha configurado manualmente la imagen en la celda:
                e.Handled = true;
            }
        }

        private void dtgvResi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Ignoramos las cabeceras
            if (e.RowIndex < 0)
            {
                return;
            }
            // Comprobamos si la columna clicada es la del botón/icono
            if (e.ColumnIndex == dtgvResi.Columns["btnSeleccionar"].Index)
            {
                DataGridViewRow fila = dtgvResi.Rows[e.RowIndex];
                // Volcamos los datos en los campos de texo del panel derecho
                txtId.Text = fila.Cells["idResidente"].Value.ToString();
                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                txtApellido1.Text = fila.Cells["apellido1"].Value.ToString();
                txtApellido2.Text = fila.Cells["apellido2"].Value.ToString();
                txtDni.Text = fila.Cells["dni"].Value.ToString();
                txtHabitacion.Text = fila.Cells["numeroHab"].Value.ToString();
                txtMotivo.Text = fila.Cells["motivSalida"].Value?.ToString();
                txtidModif.Text = fila.Cells["idUsuarioModif"].Value?.ToString();
                //Comprobamos que haya fechas, que no sean nulas, y las volcamos en los campos de date de la derecha
                if (DateTime.TryParse(fila.Cells["fechaEntrada"].Value?.ToString(), out DateTime fechaEntrada)) //Intento convertir el valor de la celda de "fechaEntrada" a tipo DateTime. Si la conversión se ejecuta se guarda el resultado en la variable fechaEntrada de la clase Residente
                {
                    dateEntrada.Value = fechaEntrada;
                }
                if (DateTime.TryParse(fila.Cells["fechaSalida"].Value?.ToString(), out DateTime fechaSalida))
                {
                    dateSalida.Value = fechaSalida;
                }
                if (DateTime.TryParse(fila.Cells["fechaModif"].Value?.ToString(), out DateTime fechaModif))
                {
                    dateModif.Value = fechaModif;
                }

                //Convertimos la info de estado a texto y lo cargarmos en el combo box
                bool estado = Convert.ToBoolean(fila.Cells["estado"].Value);
                cmbEstado.SelectedItem = estado ? "Activo" : "Inactivo";

            }
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {

            // Validación mínima de campos obligatorios
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Debe introducir un Id de residente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            if (!int.TryParse(txtId.Text, out int idResidente))
            {
                MessageBox.Show("El Id de residente debe ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtHabitacion.Text) ||
                string.IsNullOrWhiteSpace(txtDni.Text))
            {
                MessageBox.Show("Debe al menos introducir nombre, DNI y número de habitación",
                                "Datos mínimos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            if (!int.TryParse(txtHabitacion.Text, out int numeroHab))
            {
                MessageBox.Show("El número de habitación debe ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            // Validación de fecha de entrada
            if (dateEntrada.Value == null)
            {
                MessageBox.Show("Debe introducir una fecha de entrada válida", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }
            CN_Residente cnResidente = new CN_Residente();
            Residente nuevoResidente = new Residente()
            {
                idResidente = Convert.ToInt32(txtId.Text),
                nombre = txtNombre.Text,
                apellido1 = txtApellido1.Text,
                apellido2 = txtApellido2.Text,
                dni = txtDni.Text,
                numeroHab = Convert.ToInt32(txtHabitacion.Text),
                fechaEntrada = dateEntrada.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                fechaSalida = "",
                motivSalida = " ",
                estado = (cmbEstado.SelectedIndex != null && cmbEstado.SelectedItem.ToString() == "Activo"),
                idUsuarioModif = Inicio.usuarioActual.idUsuario,
                fechaModif = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

            };
            cnResidente.Crear(nuevoResidente);
            MessageBox.Show("Residente creado con éxito", "Creación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dtgvResi.DataSource = cnResidente.Listar();
            LimpiarPanel();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //Compprobamos si se ha seleccionado un usuario antes de dar al botón de guardar
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Debe seleccionar un residente para editar", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Validacion para que si se ha introducido un nuevo id sea numerico
            if (!int.TryParse(txtId.Text, out int idResidente))
            {
                MessageBox.Show("El Id de residente debe ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Validacion para que si se ha introducido una nueva habitacion sea numerico
            if (!int.TryParse(txtHabitacion.Text, out int numeroHab))
            {
                MessageBox.Show("El número de habitación debe ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un estado para el residente", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CN_Residente cnResidente = new CN_Residente();
            string fechaSalidaValor;
            if (chkSigue.Checked)
            {
                fechaSalidaValor = " ";
            }
            else
            {
                fechaSalidaValor = dateSalida.Value.ToString("yyyy-MM-dd HH:mm:ss");

            }
            Residente residenteAEditar = new Residente()
            {
                idResidente = Convert.ToInt32(txtId.Text),
                nombre = txtNombre.Text,
                apellido1 = txtApellido1.Text,
                apellido2 = txtApellido2.Text,
                dni = txtDni.Text,
                numeroHab = Convert.ToInt32(txtHabitacion.Text),
                fechaEntrada = dateEntrada.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                fechaSalida = fechaSalidaValor,
                motivSalida = txtMotivo.Text,
                estado = (cmbEstado.SelectedIndex != null && cmbEstado.SelectedItem.ToString() == "Activo"),
                idUsuarioModif = Inicio.usuarioActual.idUsuario,
                fechaModif = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            };
            cnResidente.Editar(residenteAEditar);
            MessageBox.Show("Información del residente guardada con éxito", "Edición exitos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dtgvResi.DataSource = cnResidente.Listar();
            LimpiarPanel();

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //Verifico si se ha seleccionado un usuario
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Debe seleccionar un residente para eliminar", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idResidente = Convert.ToInt32(txtId.Text);
            string nombreResidente = $"{txtNombre.Text} {txtApellido1.Text} {txtApellido2.Text}";
            CN_Residente cnResidente = new CN_Residente();
            bool tienePrescripciones = cnResidente.TienePrescripciones(idResidente);
            if (tienePrescripciones)
            {
                //Si tiene prescripciones se hace un borrado lógico
                DialogResult confirmacion = MessageBox.Show(
                    $"El residente'{nombreResidente}' tiene prescripciones asociadas a él/ella.\nSe marcará el/la residente como inactivo\n" +
                    $"Sino se ha escrito un motivo de su salida en el campo se pondrá por defeco 'Alta médica' .\n ¿Quiere continuar?", "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmacion == DialogResult.Yes)
                {
                    borradoLogico(idResidente, nombreResidente, cnResidente);

                }
            }
            else
            {
                DialogResult tipoBorrado = MessageBox.Show(
                    $"El residente'{nombreResidente}' no tiene prescripciones asociadas a él/ella.\n¿Quiere eliminar el/la residente del sistema?\n" +
                    $"SÍ se eliminará del sistema\n NO se marcará como inactivo a el/la paciente", "Borrar paciente", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (tipoBorrado == DialogResult.Yes)
                {
                    DialogResult confirmacionBorrado = MessageBox.Show("ATENCIÓN: ESTA ACCIÓN ES IRREVERSIBLE\n" +
                   $"Se eliminará residente'{nombreResidente}' del sistema.\n¿Está seguro/a?", "Confirmación borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (confirmacionBorrado == DialogResult.Yes)
                    {
                        try
                        {
                            cnResidente.EliminarResidente(idResidente);
                            LimpiarPanel();
                            dtgvResi.DataSource = cnResidente.Listar();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ha habido errores a la hora de dar borrar sel sistema a'{nombreResidente}', consulte con el administrador del sistema", "ERROR Baja", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else if (tipoBorrado == DialogResult.No)
                {
                    borradoLogico(idResidente, nombreResidente, cnResidente);
                }

            }
        }

        private void borradoLogico(int idResidente, string nombreResidente, CN_Residente cnResidente)
        {
            try
            {
                string motivoSalida;
                if (string.IsNullOrEmpty(txtMotivo.Text))
                {
                    motivoSalida = "Alta médica";
                }
                else
                {
                    motivoSalida = txtMotivo.Text;
                }
                cnResidente.ResidenteInactivo(idResidente, motivoSalida, Inicio.usuarioActual.idUsuario);
                if (string.IsNullOrEmpty(txtMotivo.Text))
                {
                    motivoSalida = "Alta médica";
                }
                else
                {
                    motivoSalida = txtMotivo.Text;
                }
                cnResidente.ResidenteInactivo(idResidente, motivoSalida, Inicio.usuarioActual.idUsuario);
                MessageBox.Show($"'{nombreResidente}' se ha dado de baja exitosamente", "Baja exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //Actualizo el data grid
                dtgvResi.DataSource = cnResidente.Listar();
                LimpiarPanel();
                //Actualizo el data grid
                dtgvResi.DataSource = cnResidente.Listar();
                LimpiarPanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ha habido errores a la hora de dar de baja a'{nombreResidente}', consulte con el administrador del sistema", "ERROR Baja", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarPanel()
        {
            txtApellido1.Clear();
            txtApellido2.Clear();
            txtDni.Clear();
            txtHabitacion.Clear();
            txtId.Clear();
            txtidModif.Clear();
            txtMotivo.Clear();
            txtNombre.Clear();
            dateEntrada.Value = DateTime.Now;
            dateSalida.Value = DateTime.Now;
            dateModif.Value = DateTime.Now;
            cmbEstado.SelectedIndex = -1;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (cmbFiltro.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un filtro de búqueda", "Seleccione filtro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string filtro = cmbFiltro.SelectedItem.ToString();
            string busqueda;

            CN_Residente cnResidente = new CN_Residente();

            if (filtro == "Estado")
            {
                if (cmbEstadoBusqueda.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un estado para la búsqueda", "Falta estado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                busqueda = cmbEstadoBusqueda.SelectedItem.ToString();
            }
            else
            {
                busqueda = txtBusqueda.Text.Trim();

                // Si el campo está vacío, reinicio el DataGridView sin mostrar mensaje
                if (string.IsNullOrWhiteSpace(busqueda))
                {
                    dtgvResi.DataSource = cnResidente.Listar();
                    LimpiarBusqueda();
                    return;
                }
            }

            var resultados = cnResidente.Buscar(filtro, busqueda);

            if (resultados.Count == 0)
            {
                // Solo muestro mensaje si había texto o estado seleccionado
                MessageBox.Show("No se encontraron resultados para la búsqueda", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtgvResi.DataSource = cnResidente.Listar();
                LimpiarBusqueda();
            }
            else
            {
                dtgvResi.DataSource = resultados;
            }
        }

        private void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            CN_Residente cnResidente=new CN_Residente();
            LimpiarBusqueda();
            dtgvResi.DataSource = cnResidente.Listar();
        }

        private void LimpiarBusqueda()
        {
            cmbFiltro.SelectedIndex = 0;
            txtBusqueda.Clear();
        }

        private void btnLimpiarInfo_Click(object sender, EventArgs e)
        {
            LimpiarPanel();
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltro.SelectedItem.ToString() == "Estado")
            {
                // Desactivo el campo de texto
                txtBusqueda.Visible = false;
                txtBusqueda.Enabled = false;

                // Activo el combo de estado
                cmbEstadoBusqueda.Visible = true;
                cmbEstadoBusqueda.Enabled = true;

                // Si aún no tiene valores, los añadimos
                if (cmbEstadoBusqueda.Items.Count == 0)
                {
                    cmbEstadoBusqueda.Items.Add("Activo");
                    cmbEstadoBusqueda.Items.Add("Inactivo");
                }
                cmbEstadoBusqueda.SelectedIndex = 0;
            }
            else
            {
                // Activo el campo de texto
                txtBusqueda.Visible = true;
                txtBusqueda.Enabled = true;

                // Desactivo el combo de estado
                cmbEstadoBusqueda.Visible = false;
                cmbEstadoBusqueda.Enabled = false;
            }
        }
    }
}
