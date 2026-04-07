using System.Data;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    public class Datos_Sucursal
    {

        private Conexion conexion = new Conexion();
        SqlCommand comando = new SqlCommand();
        SqlDataReader leer;
        DataTable tabla = new DataTable();

        public void InsertarSucursal(string nombre, string direccion, string telefono, int idVendedor, bool activo)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "INSERT INTO Sucursal (Nombre, Direccion, Telefono,IDVendedor,Activo) VALUES (@Nombre, @Direccion, @Telefono,@IDVendedor,@Activo)";
            comando.CommandType = CommandType.Text;
            comando.Parameters.AddWithValue("@nombre", nombre);
            comando.Parameters.AddWithValue("@direccion", direccion);
            comando.Parameters.AddWithValue("@telefono", telefono);
            comando.Parameters.AddWithValue("@IDVendedor", idVendedor);
            comando.Parameters.AddWithValue("@Activo", activo);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }
        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "SELECT * FROM Sucursal";
            comando.CommandType = CommandType.Text;

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.CerrarConexion();
            return tabla;
        }
    }
}
