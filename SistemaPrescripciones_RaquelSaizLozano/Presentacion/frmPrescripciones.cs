using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using EntidadPrescripciones;
using NegocioPrescripciones;
 
namespace Presentacion
{
    public partial class frmPrescripciones : Form
    {
        public frmPrescripciones()
        {
            InitializeComponent();
        }
        private void frmPrescripciones_Load(object sender, EventArgs e)
        {
            //Aplico los colores que he definido en la clase de Colores
            panel1.BackColor = Colores.colorPrincipal;
            panel2.BackColor = Colores.colorSecundario;
            btnBuscar.BackColor = Colores.colorBotonAzul;
            btnCrear.BackColor = Colores.colorBotonVerde;
            btnEliminar.BackColor = Colores.colorBotonRojo;
            btnGuardar.BackColor = Colores.colorBotonAzul;
            btnLimpiarInfo.BackColor = Colores.colorBotonAmarillo;
            btnLimpiarBusqueda.BackColor = Colores.colorBotonAmarillo;
            btnImprimir.BackColor = Color.DarkGray;
            //Cargo los registros de la base de datos de prescripciones en el data grid
            CN_Prescripcion cnPrescripcion = new CN_Prescripcion();
            dtgvPrescripciones.AutoGenerateColumns = false;
            dtgvPrescripciones.DataSource = cnPrescripcion.Listar();
            //Cargo los estados en el combo correspondiente
            cmbEstado.Items.Clear();            
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            cmbFiltro.Items.Clear();
            //Cargo los filtros en el combo correspondiente
            cmbFiltro.Items.Add("idResidente");
            cmbFiltro.Items.Add("Nombre");
            cmbFiltro.Items.Add("Apellido1");
            cmbFiltro.Items.Add("Apellido2");
            cmbFiltro.Items.Add("NumeroHabitacion");
            cmbFiltro.Items.Add("Estado");
            cmbFiltro.SelectedIndex = 0;

            //Solo si el usuario es administrador/supervisor puede crear/modificar/eliminar registros
            if (Inicio.usuarioActual.idRol == 1)
            {
                btnCrear.Visible = true;
                btnGuardar.Visible = true;
                btnEliminar.Visible = true;
                btnLimpiarInfo.Visible = true;

                txtIdPrescripcion.ReadOnly = false;
                txtNombreMed.ReadOnly = false;
                txtPautas.ReadOnly = false;
                txtLaboratorio.ReadOnly = false;
                txtidResi.ReadOnly = false;
                txtNombreResi.ReadOnly = false;
                txtApellido.ReadOnly = false;
                txtDni.ReadOnly = false;
                txtHabitacion.ReadOnly = false;
                txtidModif.ReadOnly = false;
                cmbEstado.Enabled = true;
                dateAlta.Enabled = true;
                dateModificacion.Enabled = true;
            }
            else
            {
                btnCrear.Visible = false;
                btnGuardar.Visible = false;
                btnEliminar.Visible = false;
                btnLimpiarInfo.Visible = true;
                //Pongo los campos a solo lectura para que el usuario no pueda interactuar con ellos
                txtIdPrescripcion.ReadOnly = true;
                txtNombreMed.ReadOnly = true;
                txtPautas.ReadOnly = true;
                txtLaboratorio.ReadOnly = true;
                txtidResi.ReadOnly = true;
                txtNombreResi.ReadOnly = true;
                txtApellido.ReadOnly = true;
                txtDni.ReadOnly = true;
                txtHabitacion.ReadOnly = true;
                txtidModif.ReadOnly = true;
                cmbEstado.Enabled = false;
                dateAlta.Enabled = false;
                dateModificacion.Enabled = false;
            }
        }

        //Creo una nueva prescripción
        private void btnCrear_Click(object sender, EventArgs e)
        {
            // Validación de IdPrescripción sea un dato numerico
            if (!int.TryParse(txtIdPrescripcion.Text, out int idPrescripcion))
            {
                MessageBox.Show("El Id de prescripción debe ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdPrescripcion.Focus();
                return;

            }
            // Validación de pautas al día sea un dato numerico
            if (!int.TryParse(txtPautas.Text, out int pautasDia))
            {
                MessageBox.Show("Las pautas al día deben ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPautas.Focus();
                return;

            }

            // Validación de IdResidente sea un dato numerico
            if (!int.TryParse(txtidResi.Text, out int idResidente))
            {
                MessageBox.Show("El Id de residente debe ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtidResi.Focus();
                return;

            }
            // Validación de estado sea un valor del combobox
            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un estado para la prescripción", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEstado.Focus();
                return;

            }
            CN_Prescripcion cnPrescripcion = new CN_Prescripcion();
            Prescripcion prescripcion = new Prescripcion()
            {
                idPrescripcion = idPrescripcion,
                nombreMed = txtNombreMed.Text,
                pautasDia = pautasDia,
                laboratorio = txtLaboratorio.Text,
                fechaAlta = dateAlta.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                idUsuarioModif = Inicio.usuarioActual.idUsuario,
                fechaModif = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                estado = (cmbEstado.SelectedIndex != null && cmbEstado.SelectedItem.ToString() == "Activo"),
                idResidente = idResidente

            };
            cnPrescripcion.Crear(prescripcion);
            dtgvPrescripciones.DataSource = cnPrescripcion.Listar(); //Tras crear la prescición refresco el data grid
        }

        //Limpio la información impresa en el panel de la izquierda
        private void btnLimpiarInfo_Click(object sender, EventArgs e)
        {
            LimpiarPanel();
        }

        private void LimpiarPanel()
        {
            txtApellido.Clear();
            txtDni.Clear();
            txtHabitacion.Clear();
            txtidModif.Clear();
            txtIdPrescripcion.Clear();
            txtidResi.Clear();
            txtLaboratorio.Clear();
            txtNombreMed.Clear();
            txtNombreResi.Clear();
            txtPautas.Clear();
            //Fecha por defecto de hoy
            dateAlta.Value = DateTime.Now;
            dateModificacion.Value = DateTime.Now;
            cmbEstado.SelectedIndex = -1;

        }

        //Guardo los datos de la prescripción seleccionada en la base de datos
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validación: comprobar que se ha seleccionado una prescripción
            if (string.IsNullOrWhiteSpace(txtIdPrescripcion.Text))
            {
                MessageBox.Show("Debe seleccionar una prescripción para editar", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            // Validación: IdPrescripción debe ser numérico
            if (!int.TryParse(txtIdPrescripcion.Text, out int idPrescripcion))
            {
                MessageBox.Show("El Id de prescripción debe ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdPrescripcion.Focus();
                return;

            }

            // Validación: pautas al día debe ser numérico
            if (!int.TryParse(txtPautas.Text, out int pautasDia))
            {
                MessageBox.Show("Las pautas al día deben ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPautas.Focus();
                return;

            }

            // Validación: estado debe estar seleccionado
            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un estado para la prescripción", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEstado.Focus();
                return;

            }

            // Si todas las validaciones pasan, construyo el objeto
            CN_Prescripcion cnPrescripcion = new CN_Prescripcion();
            Prescripcion prescripcion = new Prescripcion()
            {
                idPrescripcion = idPrescripcion,
                nombreMed = txtNombreMed.Text,
                pautasDia = pautasDia,
                laboratorio = txtLaboratorio.Text,
                estado = (cmbEstado.SelectedIndex != null && cmbEstado.SelectedItem.ToString() == "Activo"),
                idUsuarioModif = Inicio.usuarioActual.idUsuario,
                fechaModif = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            // Ejecuto la edición
            cnPrescripcion.Editar(prescripcion);
            MessageBox.Show("Prescripción actualizada con éxito", "Actualización exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Refresco el DataGrid y limpio el panel
            dtgvPrescripciones.DataSource = cnPrescripcion.Listar();
            LimpiarPanel();
        }

        //Elimino la prescripción o la marco como inactiva
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdPrescripcion.Text))
            {
                MessageBox.Show("Debe seleccionar una prescripción para eliminarla", "Sin prescripción seleccionada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdPrescripcion.Focus();
                return;
            }
            // Validación: IdPrescripción debe ser numérico
            if (!int.TryParse(txtIdPrescripcion.Text, out int idPrescripcion))
            {
                MessageBox.Show("El Id de prescripción debe ser un número entero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdPrescripcion.Focus();
                return;
            }

            string nombreMedicacion = txtNombreMed.Text;
            CN_Prescripcion cnPrescripcion = new CN_Prescripcion();
            // Preguntamos si se elimina (SÍ) o se marca como inactiva (NO): CANCELAR no hace nada
            DialogResult tipoBorrado = MessageBox.Show($"La prescripción '{nombreMedicacion}' puede eliminarse del sistema o marcarse como inactiva.\n\n" +
        $"Sí Se eliminará completamente del sistema.\n" +
        $"No Se marcará como inactiva.\n¿Desea eliminarla del sistema?",
        "Eliminar Prescripción",
        MessageBoxButtons.YesNoCancel,
        MessageBoxIcon.Question);
            if (tipoBorrado == DialogResult.Yes)
            {
                // Doble confirmación para borrado de la prescripción
                DialogResult confirmacionBorr = MessageBox.Show("ESTA ACCIÓN ES IRREVERSIBLE\n" + $"Se eliminará la prescripción '{nombreMedicacion}' del sistema.\n¿Está seguro/a?",
                    "Confirmar borrado de la base de datos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirmacionBorr == DialogResult.Yes)
                {
                    try
                    {
                        cnPrescripcion.Eliminar(idPrescripcion); //Borrado de la base de datos
                        MessageBox.Show($"La prescripción '{nombreMedicacion}' ha sido eliminada del sistema.", "Eliminación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dtgvPrescripciones.DataSource = cnPrescripcion.Listar();
                        LimpiarPanel();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ha habido errores al intentar elimnar la prescripción '{nombreMedicacion}', pongase en contacto con el administrador del sistema", "ERROR al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            //Marco como inactiva la prescripción pero conservo el registro
            else if (tipoBorrado == DialogResult.No)
            {
                try
                {
                    cnPrescripcion.MarcarInactivo(idPrescripcion, Inicio.usuarioActual.idUsuario);
                    MessageBox.Show($"La prescripción '{nombreMedicacion}' ha sido marcada como inactiva.", "Baja de la prescripción exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dtgvPrescripciones.DataSource = cnPrescripcion.Listar();
                    LimpiarPanel();
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ha habidpo error al intentar marcar como inactiva la prescripción '{nombreMedicacion}', pongase en contacto con el administrador del sistema", "ERROR al marcar como inactivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Búsqueda de residente por Id mientras se escribe en el campo del panel de la izquierda (autocompletado de panel izquierdo)
        private void txtidResi_TextChanged(object sender, EventArgs e)
        { //Si no hay nada escrito se limpian los campo de información del residente
            if (string.IsNullOrWhiteSpace(txtidResi.Text))
            {
                txtNombreResi.Clear();
                txtApellido.Clear();
                txtDni.Clear();
                txtHabitacion.Clear();
            }
            //Si lo que se escribe es un dato numérico, se busca dicho residente en la base de datos
            if (int.TryParse(txtidResi.Text, out int idResi))
            {
                CN_Prescripcion cnPrescripcion = new CN_Prescripcion();
                Residente residente = cnPrescripcion.ResidenteporId(idResi);
                if (residente != null)
                {
                    // Vuelco los datos del residente en el panelde la izquierda
                    txtNombreResi.Text = residente.nombre.ToString();
                    txtApellido.Text = residente.apellido1.ToString();
                    txtDni.Text = residente.dni.ToString();
                    txtHabitacion.Text = residente.numeroHab.ToString();
                }
                else
                {
                    //No encuentro al residente, reinicio los campos y aparece un mensaje en pantalla avisando al usuario
                    txtNombreResi.Clear();
                    txtApellido.Clear();
                    txtDni.Clear();
                    txtHabitacion.Clear();
                    MessageBox.Show("No existe ningún residente con ese ID", "Residente no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtidResi.Clear();
                    return;
                }
            }
            else
            {
                //El dato no es númerico no hago nada y limpio los campos
                txtNombreResi.Clear();
                txtApellido.Clear();
                txtDni.Clear();
                txtHabitacion.Clear();
                return;
            }
        }

        //Búsqueda según filtro, estado es un combox y lo demas son con textbox
        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltro.SelectedItem.ToString() == "Estado")
            {
                // Ativo ComboBox específico para estado,evitando entradas libres y errores
                txtBusqueda.Visible = false;
                cbmEstadoBusqueda.Visible = true;
                if (cbmEstadoBusqueda.Items.Count == 0)
                {
                    cbmEstadoBusqueda.Items.Add("Activo");
                    cbmEstadoBusqueda.Items.Add("Inactivo");
                }
                cbmEstadoBusqueda.SelectedIndex = 0;
            }
            else
            {
                //Activo el campo de texto para resto de casos
                txtBusqueda.Visible = true;
                cbmEstadoBusqueda.Visible = false;
            }
        }

        // Busco registros dependiendo de un filtro y el valor: reinicio si texto vacío; mensaje solo cuando realmente no hay resultados
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CN_Prescripcion cnPrescripcion = new CN_Prescripcion();
            //Si no se ha seleccionado ningun filtro salta un mensjae avisando al usuario
            if (cmbFiltro.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un filtro de búsqueda", "Seleccione filtro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtgvPrescripciones.DataSource = cnPrescripcion.Listar();
                return;
            }

            string filtro = cmbFiltro.SelectedItem.ToString();
            string busqueda;

            if (filtro == "Estado")
            {
                // Para Estado, el valor viene del ComboBox (no se permite texto libre)
                if (cbmEstadoBusqueda.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un estado para la búsqueda", "Falta estado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtgvPrescripciones.DataSource = cnPrescripcion.Listar();
                    return;
                }
                busqueda = cbmEstadoBusqueda.SelectedItem.ToString();
            }
            else
            {
                // Para otros filtros, tomamos el texto; si está vacío, reiniciamos 
                busqueda = txtBusqueda.Text.Trim();

                // Si el campo está vacío, reinicio el DataGridView sin mostrar mensaje
                if (string.IsNullOrWhiteSpace(busqueda))
                {
                    dtgvPrescripciones.DataSource = cnPrescripcion.Listar();
                    LimpiarBusqueda();
                    return;
                }
            }

            //Ejecuto la búsqueda
            var resultados = cnPrescripcion.Buscar(filtro, busqueda);

            if (resultados.Count == 0)
            {
                //Si no hay resultados acorde a la búsqueda salta un mensaje avisando al usuario, se limpia los campos de búsqueda y se muestran todos los registros en el data grid
                MessageBox.Show("No se encontraron resultados para la búsqueda", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtgvPrescripciones.DataSource = cnPrescripcion.Listar();
                LimpiarBusqueda();
                return;
            }
            else
            {
                dtgvPrescripciones.DataSource = resultados; //Muestro los resultados de la búsqueda
            }
        }

        //Reseteo los valores de busqueda a valores por defecto
        private void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            CN_Prescripcion cnPrescripcion = new CN_Prescripcion();
            LimpiarBusqueda();
            dtgvPrescripciones.DataSource = cnPrescripcion.Listar();
        }

        private void LimpiarBusqueda()
        {
            cmbFiltro.SelectedIndex = 0;
            txtBusqueda.Clear();
            cbmEstadoBusqueda.SelectedIndex = -1;
            txtBusqueda.Visible = true;
            cbmEstadoBusqueda.Visible = false;
        }

        private void dtgvPrescripciones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignorar clics en cabecera
            if (e.RowIndex < 0)
            {
                return;
            }
            // Solo si se clicó la columna de selección 
            if (e.ColumnIndex == dtgvPrescripciones.Columns["btnSeleccionar"].Index)
            {
                DataGridViewRow fila = dtgvPrescripciones.Rows[e.RowIndex];
                txtIdPrescripcion.Text = fila.Cells["idPrescripcion"].Value?.ToString();
                txtNombreMed.Text = fila.Cells["nombreMedicacion"].Value?.ToString();
                txtPautas.Text = fila.Cells["pautasDia"].Value?.ToString();
                txtLaboratorio.Text = fila.Cells["laboratorio"].Value?.ToString();
                // Fechas: TryParse evita excepciones si vienen nulas o con formato inesperado
                if (DateTime.TryParse(fila.Cells["fechaAlta"].Value?.ToString(), out DateTime fechaAlta))
                {
                    dateAlta.Value = fechaAlta;
                }
                if (DateTime.TryParse(fila.Cells["fechaModif"].Value?.ToString(), out DateTime fechaModif))
                {
                    dateModificacion.Value = fechaModif;
                }
                //Usuario que modificó por última vez
                txtidModif.Text = fila.Cells["idUsuarioModif"].Value?.ToString();
                //Represento como texto las opciones de Estado
                cmbEstado.SelectedItem = Convert.ToBoolean(fila.Cells["estado"].Value) ? "Activo" : "Inactivo";
                txtidResi.Text = fila.Cells["idResidente"].Value?.ToString();
                txtNombreResi.Text = fila.Cells["nombreResidente"].Value?.ToString();
                txtApellido.Text = fila.Cells["apellido1"].Value?.ToString();
                txtDni.Text = fila.Cells["dni"].Value?.ToString();
                txtHabitacion.Text = fila.Cells["numeroHab"].Value?.ToString();
            }
        }

        //Genero el informe de residentes y prescripciones en la carpeta de Informe
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            CN_Residente cnResidente = new CN_Residente();
            CN_Prescripcion cnPrescripcion = new CN_Prescripcion();
            // Obtengo datos completos de ambas tablas
            var residentes = cnResidente.Listar();
            //Filtro para que solo salgan las prescripciones activas
            var prescripciones = cnPrescripcion.Listar().Where(p => p.estado).ToList();
            GenerarInforme(residentes, prescripciones);
        }

        // Construyo el informe en Excel con dos secciones (RESIDENTES, PRESCRIPCIONES) y lo guardo en ..\Informe
        private void GenerarInforme(List<Residente> residentes, List<Prescripcion> prescripciones)
        {
            //Mensaje para elegir donde se guardará el archivo
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel (*.xlsx)|*.xlsx"; // Solo permite guardar como Excel
            saveFileDialog.FileName = "InformeResidentesPrescripciones.xlsx"; //Nombre por defecto
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string ruta = saveFileDialog.FileName;
            
            using (var workbook = new XLWorkbook())
            {
                //Hoja con info de los residentes
                var worksheet1 = workbook.Worksheets.Add("Residentes");
                worksheet1.Cell(1, 1).Value = "Nombre Residente";
                worksheet1.Cell(1, 2).Value = "1 Apellido Residente";
                worksheet1.Cell(1, 3).Value = "2º Apellido Residente";
                worksheet1.Cell(1, 4).Value = "DNI Residente";
                worksheet1.Cell(1, 5).Value = "Habitación del residente";
                worksheet1.Cell(1, 6).Value = "Estado";
                //Colores personalizados al igual que el programa
                worksheet1.Range("A1:F1").Style.Fill.BackgroundColor = XLColor.FromColor(Colores.colorPrincipal);
                int fila = 2;
                //Recorremos la lista de los residentes y volcamos toda la info a partir de la 2 fila
                foreach(var resi in residentes)
                {
                    worksheet1.Cell(fila, 1).Value = resi.nombre;
                    worksheet1.Cell(fila,2).Value = resi.apellido1;
                    worksheet1.Cell(fila,3).Value = resi.apellido2;
                    worksheet1.Cell(fila,4).Value=resi.dni;
                    worksheet1.Cell(fila, 5).Value = resi.numeroHab;
                    worksheet1.Cell(fila, 6).Value = resi.estado ? "Activo" : "Inactivo";
                    fila++;
                }
               worksheet1.Columns().AdjustToContents();
                //2 hoja con las prescripciones
                var worksheet2 = workbook.Worksheets.Add("Prescripciones");
                worksheet2.Cell(1, 1).Value = "Nombre del medicamento";
                worksheet2.Cell(1, 2).Value = "Laboratorio";
                worksheet2.Cell(1, 3).Value = "Pautas al día";
                worksheet2.Cell(1, 4).Value = "Fecha de Alta";
                worksheet2.Cell(1, 5).Value = "Nombre del residente";
                worksheet2.Range("A1:F1").Style.Fill.BackgroundColor = XLColor.FromColor(Colores.colorSecundario);
                fila = 2;
                foreach(var p in prescripciones)
                {
                    //Buscamos el residente asociado a la prescripción
                    var residente=residentes.FirstOrDefault(r => r.idResidente == p.idResidente);
                    worksheet2.Cell(fila, 1).Value = p.nombreMed;
                    worksheet2.Cell(fila, 2).Value = p.laboratorio;
                    worksheet2.Cell(fila,3).Value = p.pautasDia;
                    worksheet2.Cell(fila, 4).Value = p.fechaAlta;
                    if (residente != null) //Si existe el residente se pone el nombre en el informe
                    {
                        worksheet2.Cell(fila,5).Value=p.nombreResidente;
                    }
                    fila++;
                }
                worksheet2.Columns().AdjustToContents();
                workbook.SaveAs(ruta);
            }
                // Mensaje al usuario con la ruta final generada
                MessageBox.Show($"Informe generado en: {ruta}", "Informe CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //Al generar el archivo se abirá automaticamente
            Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
        }
        // Dibuja el icono (imagen) centrado en la celda de la columna del botón de seleccionar
        private void dtgvPrescripciones_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Ignoramos cabeceras
            if (e.RowIndex < 0)
            {
                return;
            }
            // Solo pintamos en la columna específica del botón seleccionar
            if (e.ColumnIndex == dtgvPrescripciones.Columns["btnSeleccionar"].Index)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);

                // Definimos el tamaño del icono
                int iconWidth = 30;
                int iconHeight = 30;

                // Centramos el icono en la celda
                int x = e.CellBounds.Left + (e.CellBounds.Width - iconWidth) / 2;
                int y = e.CellBounds.Top + (e.CellBounds.Height - iconHeight) / 2;


                e.Graphics.DrawImage(Prescripciones_RaquelSaiz.Properties.Resources.enfermera, new Rectangle(x, y, iconWidth, iconHeight));

                e.Handled = true; // indicamos que ya hemos pintado la celda
            }
        }
    }
}


