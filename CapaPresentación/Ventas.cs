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
    public partial class Ventas : Form
    {

        private DataTable dt;
        Negocio cn = new Negocio();
        private double PagoTotal = 0;

        public Ventas()
        {
            InitializeComponent();

            dt = new DataTable();
            dt.Columns.Add("Codigo");
            dt.Columns.Add("Producto");
            dt.Columns.Add("Precio por Unidad");
            dt.Columns.Add("Cantidad");
            dt.Columns.Add("Precio Total");

            dataGridView3.DataSource = dt;

            txtNumFactura.Text = cn.consultaFactura();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregarP_Click(object sender, EventArgs e)
        {
            var resul = cn.consultaInventario(txtCodigoProducto.Text);
            DataRow row = dt.NewRow();

            row["Codigo"] = txtCodigoProducto.Text;
            row["Producto"] = resul.Item1;
            row["Precio por Unidad"] = resul.Item2;
            row["Cantidad"] = txtCantidad.Text;
            row["Precio Total"] = Int32.Parse(txtCantidad.Text) * double.Parse(resul.Item2);

            dt.Rows.Add(row);

            PagoTotal = PagoTotal + (Int32.Parse(txtCantidad.Text) * double.Parse(resul.Item2));

            lblPagoTotal.Text = PagoTotal.ToString();

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var result = cn.consultaCliente(txtCedulaCliente.Text);

            txtCliente.Text = result.Item1;
        }

        private void btnFactura_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gracias por su compra!");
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
            txtCedulaCliente.Text = "";
            txtCliente.Text = "";
            txtCodigoProducto.Text = "";
            txtNumFactura.Text = "";

        }
    }
}
