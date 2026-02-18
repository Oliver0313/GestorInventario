using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;


namespace CapaNegocio
{
    public class Negocio
    {
        DBConexion cn = new DBConexion();

        public int connSql(string user, string contra)
        {
            return cn.datoslogin(user, contra);
        }

        public DataTable ConsultaDT()
        {
            return cn.ConsultaUsuario();
        }

        public int AgregarUsuario(string nom, string apell, string cedu, string tel, string user, string contra)
        {
            return cn.AgregarUsuario(nom, apell, cedu, tel, user, contra);
        }

        public int EditarUsuario(string nom, string apell, string cedu, string tel, string user, string contra)
        {
            return cn.EditarUsuario(nom, apell, cedu, tel, user, contra);
        }

        public int EliminarUsuario(string cedu)
        {
            return cn.EliminarUsuario(cedu);
        }

        public DataTable ConsultaDT2()
        {
            return cn.ConsultaInventario();
        }

        public int AgregarProcucto(string prod, string cod, string prec, string can)
        {
            return cn.AgregarProducto(prod, cod, prec, can);
        }

        public int EliminarProducto(string cod)
        {
            return cn.EliminarProducto(cod);
        }

        public int EditarProducto(string prod, string cod, string prec, string can)
        {
            return cn.EditarProducto(prod, cod, prec, can);
        }

        public string consultaFactura()
        {
            return cn.consultaFactura();
        }

        public Tuple<string, string> consultaInventario(string cod)
        {
            return cn.consultaInventario(cod);
        }

        public Tuple<string> consultaCliente(string cod)
        {
            return cn.consultaCliente(cod);
        }

    }
}
