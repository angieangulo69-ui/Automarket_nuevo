using System.Data;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    public class Datos_Categoria
    {

        private Conexion conexion = new Conexion();
        SqlCommand comando = new SqlCommand();
        SqlDataReader leer;
        DataTable tabla = new DataTable();

        public void Insertar(string nombre, string descripcion)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "INSERT INTO CategoriaVehiculo (NombreCategoria , Descripcion) VALUES (@NombreCategoria , @Descripcion)";
            comando.CommandType = CommandType.Text;
            comando.Parameters.AddWithValue("@NombreCategoria", nombre);
            comando.Parameters.AddWithValue("@Descripcion", descripcion);
            comando.ExecuteNonQuery(); // Ejecuta la consulta de inserción
            comando.Parameters.Clear();
        }
        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "SELECT * FROM CategoriaVehiculo";
            comando.CommandType = CommandType.Text;

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.CerrarConexion();
            return tabla;
        }
    }
}
