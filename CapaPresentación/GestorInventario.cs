using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentación
{
    public partial class GestorInventario : Form
    {
        public GestorInventario()
        {
            InitializeComponent();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            Usuarios v1 = new Usuarios();
            this.Hide();
            v1.ShowDialog();
            this.Show();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            Inventario v1 = new Inventario();
            this.Hide();
            v1.ShowDialog();
            this.Show();
            this.Hide();
        }

        private void btnUsuarios2_Click(object sender, EventArgs e)
        {
            Usuarios v1 = new Usuarios();
            this.Hide();
            v1.ShowDialog();
            this.Show();
            this.Hide();
        }

        private void btnInventario2_Click(object sender, EventArgs e)
        {
            Inventario v1 = new Inventario();
            this.Hide();
            v1.ShowDialog();
            this.Show();
            this.Hide();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Login v1 = new Login();
            this.Hide();
            v1.ShowDialog();
            this.Show();
        }

        private void btnVenta_Click(object sender, EventArgs e)
        {
            Ventas v1 = new Ventas();
            this.Hide();
            v1.ShowDialog();
            this.Show();
            this.Hide();
        }
    }
}
