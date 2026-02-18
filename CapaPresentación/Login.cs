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
    public partial class Login : Form
    {

        Negocio cn = new Negocio();
        public Login()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAcceder_Click(object sender, EventArgs e)
        {
            if (cn.connSql(txtUsuario.Text, txtContra.Text) == 1)
            {

                this.Hide();

                GestorInventario inicio = new GestorInventario();
                inicio.Show();

            }        
            else
            {
                MessageBox.Show("Usuario o Contraseña Incorrecta");
            }
        }

        private void bntAcceder2_Click(object sender, EventArgs e)
        {
            if (cn.connSql(txtUsuario.Text, txtContra.Text) == 1)
            {

                this.Hide();

                GestorInventario inicio = new GestorInventario();
                inicio.Show();
            }
            else
            {
                MessageBox.Show("Usuario o Contraseña Incorrecta");
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
