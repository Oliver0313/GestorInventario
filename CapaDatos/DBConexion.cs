using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class DBConexion
    {

        static string conexionstring = "Data Source=.;Initial Catalog=DB_inventario;Integrated Security=True";

        SqlConnection cnn = new SqlConnection(conexionstring);

        public int datoslogin(string Usuario, string Contrasena)
        {
            int count;
            cnn.Open();

            string Query = "Select Count(*) From Cliente where Usuario = '" + Usuario + "'" +
                " and Contrasena = '" + Contrasena + "'";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            count = Convert.ToInt32(cmd.ExecuteScalar());

            cnn.Close();
            return count;
        }

        public DataTable ConsultaUsuario()
        {
            string Query = "Select * From Cliente";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            SqlDataAdapter dt = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            dt.Fill(tabla);

            return tabla;
        }

        public int AgregarUsuario(string nom, string apell, string cedu, string tel, string user, string contra)
        {
            int flag = 0;
            cnn.Open();
            string Query = "insert into Cliente values ('" + nom + "','" + apell + "','" + cedu + "','" + tel + "','" + user + "','" + contra + "')";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            flag = cmd.ExecuteNonQuery();
            cnn.Close();

            return flag;
        }

        public int EditarUsuario(string nom, string apell, string cedu, string tel, string user, string contra)
        {
            int flag = 0;
            cnn.Open();
            string Query = "Update Cliente set nombre ='" + nom + "', apellido = '" + apell + "', cedula = '" + cedu +
                "', telefono = '" + tel + "', usuario = '" + user + "', contrasena = '" + contra + "' where cedula = '" + cedu + "'";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            flag = cmd.ExecuteNonQuery();
            cnn.Close();

            return flag;
        }

        public int EliminarUsuario(string cedu)
        {
            int flag = 0;
            cnn.Open();
            string Query = "Delete From Cliente where cedula = '" + cedu + "'";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            flag = cmd.ExecuteNonQuery();
            cnn.Close();

            return flag;
        }

        public DataTable ConsultaInventario()
        {
            string Query = "Select * From Almacen";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            SqlDataAdapter dt = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            dt.Fill(tabla);

            return tabla;
        }

        public int AgregarProducto(string prod, string cod, string prec, string can)
        {
            int flag = 0;
            cnn.Open();
            string Query = "insert into Almacen values ('" + prod + "','" + cod + "','" + prec + "','" + can + "')";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            flag = cmd.ExecuteNonQuery();
            cnn.Close();

            return flag;
        }

        public int EliminarProducto(string cod)
        {
            int flag = 0;
            cnn.Open();
            string Query = "Delete From Almacen where codigo = '" + cod + "'";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            flag = cmd.ExecuteNonQuery();
            cnn.Close();

            return flag;
        }

        public int EditarProducto(string prod, string cod, string prec, string can)
        {
            int flag = 0;
            cnn.Open();
            string Query = "Update Almacen set producto ='" + prod + "', codigo = '" + cod + "', precio = '" + prec +
                "', cantidad = '" + can + "' where codigo = '" + cod + "'";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            flag = cmd.ExecuteNonQuery();
            cnn.Close();

            return flag;
        }

        public string consultaFactura()
        {
            cnn.Open();
            string resultado = "NULL";
            string Query = "select (select distinct top 1 numFactura from facturar order by numFactura desc) +1 as NumeroDeFactura";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            SqlDataReader registro = cmd.ExecuteReader();

            if (registro.Read())
            {
                resultado = registro["NumeroDeFactura"].ToString();

            }
            cnn.Close();
            return resultado;

        }

        public Tuple<string, string> consultaInventario(string cod)
        {
            cnn.Open();
            string resultado = "NULL";
            string resultado1 = "NULL";
            string Query = "select * from Almacen where codigo = " + cod + "";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            SqlDataReader registro = cmd.ExecuteReader();

            if (registro.Read())
            {
                resultado = registro["Producto"].ToString();
                resultado1 = registro["Precio"].ToString();
            }
            cnn.Close();
            return Tuple.Create(resultado, resultado1);
        }

        public Tuple<string> consultaCliente(string cod)
        {
            cnn.Open();
            string resultado = "NULL";
            string Query = "select Nombrec +' '+Apellidoc as Nombre from Cliente2 where CodigoC = '" + cod + "'";
            SqlCommand cmd = new SqlCommand(Query, cnn);
            SqlDataReader registro = cmd.ExecuteReader();

            if (registro.Read())
            {
                resultado = registro["Nombre"].ToString();

            }
            cnn.Close();
            return Tuple.Create(resultado);
        }
   
    }
}
