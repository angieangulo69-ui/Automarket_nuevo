using System.Data;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    public class Datos_Cliente
    {    
            private Conexion conexion = new Conexion();
            SqlCommand comando = new SqlCommand();
            SqlDataReader leer;
            DataTable tabla = new DataTable();

        public void Insertar(string nombreCompleto, string identificacion, Boolean activo, DateTime fecharegistro, DateTime fechanacimiento )
            {
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "INSERT INTO Cliente (NombreCompleto,identificacion,activo,FechaRegistro, FechaNacimiento) VALUES (@NombreCompleto,@Identificacion,@Activo,@FechaRegistro,@FechaNacimiento)";
                comando.CommandType = CommandType.Text;
                comando.Parameters.AddWithValue("@Nombre", nombreCompleto);
                comando.Parameters.AddWithValue("@Identificacion", identificacion);
                comando.Parameters.AddWithValue("@Activo", activo); 
                comando.Parameters.AddWithValue("@FechaRegistro", fecharegistro);
                comando.Parameters.AddWithValue("@FechaNacimiento", fechanacimiento);
                comando.ExecuteNonQuery();
                comando.Parameters.Clear();
                conexion.CerrarConexion();
            
        }
        public int ObtenerCantidad()
        {
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "SELECT COUNT(*) FROM Cliente";

            int cantidad = (int)comando.ExecuteScalar();

            conexion.CerrarConexion();
            return cantidad;
        }

        public bool ExisteIdentificacion(string identificacion)
        {
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "SELECT COUNT(*) FROM Cliente WHERE Identificacion = @Identificacion";

            comando.Parameters.AddWithValue("@Identificacion", identificacion);

            int existe = (int)comando.ExecuteScalar();

            comando.Parameters.Clear();
            conexion.CerrarConexion();

            return existe > 0;
        }

        public DataTable Mostrar()
            {
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "SELECT * FROM Cliente";
                comando.CommandType = CommandType.Text;

                leer = comando.ExecuteReader();
                tabla.Load(leer);

                conexion.CerrarConexion();
                return tabla;
            }
        
    }
}

