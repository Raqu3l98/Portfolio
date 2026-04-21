using DatosPrescripciones;
using NegocioPrescripciones;
using Presentacion;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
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

namespace Prescripciones_RaquelSaiz
{
    public partial class frmInforme : Form
    {
        CN_Informe negocio = new CN_Informe();
        public frmInforme()
        {
            InitializeComponent();
        }

        private void frmInforme_Load(object sender, EventArgs e)
        {
            panel1.BackColor=Colores.colorPrincipal;
            btnExcel.BackColor = Colores.colorBotonVerde;
            btnPDF.BackColor=Colores.colorBotonRojo;
            btnAnnadirTodos.BackColor = Colores.colorBotonAzul;
            btnQuitarTodos.BackColor = Colores.colorBotonRojo;
           //Obtengo los nombres de las columnas de la tabla de residentes
            var camposResi = negocio.ObtenerCamposResidentes();
            foreach (var campo in camposResi)
            {
                //Añadimos cada campo a la lista de posibles campos a seleccionar
                lstPsiblesResi.Items.Add(campo);
            }
            //Obtengo los nombres de las columnas de la tabla de prescripciones
            var camposPres = negocio.ObtenerCamposPrescripcion();
            foreach (var campo in camposPres)
            {
                //Añadimos cada campo a la lista de posibles campos a seleccionar
                lstPosiblesPres.Items.Add(campo);
            }

        }

        private void btnAnnadirResi_Click(object sender, EventArgs e)
        {
            if (lstPsiblesResi.SelectedItem == null)
            {
                return;
            }
            //Movemos el campo que hayamos seleccionado de la lista de posibles a seleccionados para sacarlo en el informe
            string campo = lstPsiblesResi.SelectedItem.ToString();
            lstSeleccResi.Items.Add(campo);
            lstPsiblesResi.Items.Remove(campo);
        }

        private void btnQuitarResi_Click(object sender, EventArgs e)
        {
            if (lstSeleccResi.SelectedItem == null)
            {
                return;
            }
            string campo = lstSeleccResi.SelectedItem.ToString();
            lstPsiblesResi.Items.Add(campo);
            lstSeleccResi.Items.Remove(campo);

        }

        private void btnAnnadirPres_Click(object sender, EventArgs e)
        {
            if (lstPosiblesPres.SelectedItem == null)
            {
                return;
            }
            string campo = lstPosiblesPres.SelectedItem.ToString();
            lstSeleccPres.Items.Add(campo);
            lstPosiblesPres.Items.Remove(campo);
        }

        private void btnQuitarPres_Click(object sender, EventArgs e)
        {
            if (lstSeleccPres.SelectedItem == null)
            {
                return;
            }
            string campo = lstSeleccPres.SelectedItem.ToString();
            lstPosiblesPres.Items.Add(campo);
            lstSeleccPres.Items.Remove(campo);
        }

        private void btnAnnadirTodos_Click(object sender, EventArgs e)
        {
            foreach (var item in lstPosiblesPres.Items)
            {
                lstSeleccPres.Items.Add(item);
            }
            foreach (var item in lstPsiblesResi.Items)
            {
                lstSeleccResi.Items.Add(item);

            }
            lstPosiblesPres.Items.Clear();
            lstPsiblesResi.Items.Clear();

        }

        private void btnQuitarTodos_Click(object sender, EventArgs e)
        {
            foreach (var item in lstSeleccPres.Items)
            {
                lstPosiblesPres.Items.Add(item);
            }
            foreach (var item in lstSeleccResi.Items)
            {
                lstPsiblesResi.Items.Add(item);
            }
            lstSeleccResi.Items.Clear();
            lstSeleccPres.Items.Clear();

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            // Convertimos los elementos de los ListBox a listas de strings
            // Cast<string>() convierte cada elemento del ListBox a string
            // ToList() crea una List<string> con todos esos elementos
            List<string> camposResi = lstSeleccResi.Items.Cast<string>().ToList();
            List<string> camposPres = lstSeleccPres.Items.Cast<string>().ToList();
            if (camposResi.Count == 0 && camposPres.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un campo de cada tabla");
                return;

            }
            // Llamamos a la capa de negocio para obtener los datos combinados
            // de las tablas según los campos seleccionados
            // El resultado es un DataTable (estructura similar a una tabla SQL)
            DataTable datos = negocio.ObtenerDatosInforme(camposResi, camposPres);
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel (*.xlsx)|*.xlsx";
            saveFileDialog.FileName = "Informe.xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Creamos un nuevo libro de Excel usando la librería ClosedXML
                var workbook = new ClosedXML.Excel.XLWorkbook();
                // Añadimos una hoja de cálculo al libro con los datos del DataTable
                // "Informe" es el nombre que tendrá la hoja
                workbook.Worksheets.Add(datos, "Informe");
                // Guardamos el libro en la ruta que eligió el usuario
                workbook.SaveAs(saveFileDialog.FileName);
                MessageBox.Show("Informe Excel generado correctamente");
                // Abrimos automáticamente el archivo Excel con la aplicación predeterminada
                // UseShellExecute = true permite abrir el archivo con el programa asociado
                Process.Start(new ProcessStartInfo(saveFileDialog.FileName) { UseShellExecute = true });
            }
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            List<string> camposResi = lstSeleccResi.Items.Cast<string>().ToList();
            List<string> camposPres = lstSeleccPres.Items.Cast<string>().ToList();
            if (camposResi.Count == 0 && camposPres.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un campo de cada tabla");
                return;

            }
            DataTable datos = negocio.ObtenerDatosInforme(camposResi, camposPres);
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "^PDF (*.pdf)|*.pdf";
            saveFileDialog.FileName = "Informe.pdf";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                //Determino el tipo de licencia que si peta
                QuestPDF.Settings.License = LicenseType.Community;
                var documento = new InformePDF(datos);
                documento.GeneratePdf(saveFileDialog.FileName);
                MessageBox.Show("Informe PDF generado correctamente.");
                Process.Start(new ProcessStartInfo(saveFileDialog.FileName) { UseShellExecute = true });
            }
        }
    }
}
