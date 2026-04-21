using CapaEntidad;
using CapaNegocios;
using CapaPresentacion.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class frmUsuarios : Form
    {
        public frmUsuarios()
        {
            InitializeComponent();
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            cboEstado.Items.Add(new OpcionCombo() { Valor = 1, Texto = "Activo" });
            cboEstado.Items.Add(new OpcionCombo() { Valor = 0, Texto = "No Activo" });
            cboEstado.DisplayMember = "Texto";
            cboEstado.ValueMember = "Valor";
            cboEstado.SelectedIndex = 0;
            txtId.Text = "0";
            List<Rol> listaRol = new CN_Rol().CNListar();
            foreach (Rol item in listaRol)
            {
                cboRol.Items.Add(new OpcionCombo() { Valor = item.IdRol, Texto = item.Descripcion });
            }
            cboRol.DisplayMember = "Texto";
            cboRol.ValueMember = "Valor";
            cboRol.SelectedIndex = 0;
            foreach (DataGridViewColumn columna in dgvData.Columns)
            {
                if (columna.Visible == true && !(columna is DataGridViewButtonColumn))
                {
                    cboBusqueda.Items.Add(new OpcionCombo() { Valor = columna.Index, Texto = columna.HeaderText });
                }
            }
            cboBusqueda.DisplayMember = "Texto";
            cboBusqueda.ValueMember = "Valor";
            cboBusqueda.SelectedIndex = 0;
            List<Usuario> listaUsuarios = new CN_Usuario().Listar();
            foreach (Usuario item in listaUsuarios)
            {
                dgvData.Rows.Add(new object[] {"",item.IdUsuario, item.Documento,item.NombreCompleto,item.Correo,item.clave,item.oRol.IdRol,item.oRol.Descripcion,
                    item.Estado==true ?1:0,
                    item.Estado== true ? "Activo" : "No Activo" });
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            dgvData.Rows.Add(new object[]{
                "",
                txtUsuario.Text,
                txtNombre.Text,
                txtCorreo.Text,
                txtPassword.Text,
                ((OpcionCombo)cboRol.SelectedItem).Valor.ToString(),
                ((OpcionCombo)cboRol.SelectedItem).Texto.ToString(),
                ((OpcionCombo)cboEstado.SelectedItem).Valor.ToString(),
                ((OpcionCombo)cboEstado.SelectedItem).Valor.ToString(),
            });
            Limpiar();
        }

        private void Limpiar()
        {
            txtUsuario.Text = "0";
            txtNombre.Text = "";
            txtCorreo.Text = "";
            txtPassword.Text = "";
            txtConfirmarPass.Text = "";
            cboRol.SelectedItem = 0;
            cboEstado.SelectedItem = 0;
            txtUsuario.Select();
        }

        private void dgvData_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            if (e.ColumnIndex == 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                var w = Properties.Resources.page_edit.Width;
                var h = Properties.Resources.page_edit.Height;
                var x = e.CellBounds.Left + (e.CellBounds.Width - w) / 2;
                var y = e.CellBounds.Top + (e.CellBounds.Height - h) / 2;
                e.Graphics.DrawImage(Properties.Resources.page_edit, new Rectangle(x, y, w, h));
                e.Handled = true;
            }
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvData.Columns[e.ColumnIndex].Name == "btnSeleccionar")
            {
                int indice = e.RowIndex;
                if (indice >= 0)
                {
                    txtId.Text = dgvData.Rows[indice].Cells["IdUsuario"].Value.ToString();
                    txtUsuario.Text = dgvData.Rows[indice].Cells["Documento"].Value.ToString();
                    txtNombre.Text = dgvData.Rows[indice].Cells["NombreCompleto"].Value.ToString();
                    txtCorreo.Text = dgvData.Rows[indice].Cells["Correo"].Value.ToString();
                    txtPassword.Text = dgvData.Rows[indice].Cells["Clave"].Value.ToString();
                    txtConfirmarPass.Text = dgvData.Rows[indice].Cells["Clave"].Value.ToString();
                    txtIndice.Text=indice.ToString();
                    foreach (OpcionCombo oc in cboRol.Items)
                    {
                        if (Convert.ToInt32(oc.Valor) == Convert.ToInt32(dgvData.Rows[indice].Cells["IdRol"].Value))
                        {
                            int indice_combo=cboRol.Items.IndexOf(oc);
                            cboRol.SelectedIndex = indice_combo;
                            break;
                        }
                    }
                    foreach(OpcionCombo oc in cboEstado.Items)
                    {
                        if (Convert.ToInt32(oc.Valor) == Convert.ToInt32(dgvData.Rows[indice].Cells["EstadoValor"].Value))
                        {
                            int indice_combo=cboEstado.Items.IndexOf(oc);
                            cboEstado .SelectedIndex = indice_combo;  
                            break;
                        }
                    }
                }
            }
        }
    }
}
