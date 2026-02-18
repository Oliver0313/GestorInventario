using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentación
{
    public partial class Inventario : Form
    {
        Negocio cn = new Negocio();
        public Inventario()
        {
            InitializeComponent();
            dataGridView2.DataSource = cn.ConsultaDT2();
        }

        private void btnGuardar3_Click(object sender, EventArgs e)
        {
            cn.AgregarProcucto(txtProducto.Text, txtCodigo.Text, txtPrecio.Text, txtCantidad.Text);
            dataGridView2.DataSource = cn.ConsultaDT2();
        }

        private void btnEditar3_Click(object sender, EventArgs e)
        {
            cn.EditarProducto(txtProducto.Text, txtCodigo.Text, txtPrecio.Text, txtCantidad.Text);
            dataGridView2.DataSource = cn.ConsultaDT2();
        }

        private void btnEliminar3_Click(object sender, EventArgs e)
        {
            cn.EliminarProducto(txtCodigo.Text);
            dataGridView2.DataSource = cn.ConsultaDT2();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            GestorInventario v1 = new GestorInventario();
            this.Hide();
            v1.ShowDialog();
            this.Show();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCantidad.Text = "";
            txtBuscar.Text = "";
            txtCodigo.Text = "";
            txtPrecio.Text = "";
            txtProducto.Text = "";
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
