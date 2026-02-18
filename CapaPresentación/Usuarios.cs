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
    public partial class Usuarios : Form
    {

        Negocio cn = new Negocio();
        
        public Usuarios()
        {
            InitializeComponent();
            dataGridView1.DataSource = cn.ConsultaDT();

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = cn.ConsultaDT();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = cn.ConsultaDT();

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = cn.ConsultaDT();

        }

        private void btnGuardar2_Click(object sender, EventArgs e)
        {
            cn.AgregarUsuario(txtNombre.Text, txtApellido.Text, txtCedula.Text, txtTelefono.Text, txtUsuario.Text, txtContra.Text);
            dataGridView1.DataSource = cn.ConsultaDT();
        }

        private void btnEditar2_Click(object sender, EventArgs e)
        {
            cn.EditarUsuario(txtNombre.Text, txtApellido.Text, txtCedula.Text, txtTelefono.Text, txtUsuario.Text, txtContra.Text);
            dataGridView1.DataSource = cn.ConsultaDT();
        }

        private void btnEliminar2_Click(object sender, EventArgs e)
        {
            cn.EliminarUsuario(txtCedula.Text);
            dataGridView1.DataSource = cn.ConsultaDT();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            GestorInventario v1 = new GestorInventario();
            this.Hide();
            v1.ShowDialog();
            this.Show();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCedula.Text = "";
            txtContra.Text = "";
            txtTelefono.Text = "";
            txtUsuario.Text = "";
   
        }
    }
}
