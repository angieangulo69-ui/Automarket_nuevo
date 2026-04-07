using System.Data;
using System.Data.SqlClient;

namespace Acceso_Datos
{
   public class Datos_VehiculoSucursal
    {

        private Conexion conexion = new Conexion();
        SqlCommand comando = new SqlCommand();
        SqlDataReader leer;
        DataTable tabla = new DataTable();

        public void Insertar( int idSucursal,int idVehiculo, int cantidad)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "INSERT INTO VehiculoSucursal (idSucursal,idVehiculo, Cantidad ) VALUES ( @IdSucursal, @IdVehiculo, @Cantidad)";
            comando.CommandType = CommandType.Text;
            comando.Parameters.AddWithValue("@idSucursal", idSucursal);
            comando.Parameters.AddWithValue("@idVehiculo", idVehiculo);
            comando.Parameters.AddWithValue("@Cantidad", cantidad);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "SELECT * FROM VehiculoSucursal";
            comando.CommandType = CommandType.Text;

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.CerrarConexion();
            return tabla;
        }
    }
}
