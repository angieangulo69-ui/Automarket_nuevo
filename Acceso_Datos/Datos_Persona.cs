using System.Data;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    public class Datos_Persona
    {
        private Conexion conexion = new Conexion();
        SqlCommand comando = new SqlCommand();
        SqlDataReader leer;
        DataTable tabla = new DataTable();

        public void Insertar(string nombre, string apellido, int edad)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "INSERT INTO Persona (Nombre, Apellido, Edad) VALUES (@Nombre, @Apellido, @Edad)";
            comando.CommandType = CommandType.Text;
            comando.Parameters.AddWithValue("@Nombre", nombre);
            comando.Parameters.AddWithValue("@Apellido", apellido);
            comando.Parameters.AddWithValue("@Edad", edad);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }
        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "SELECT * FROM Persona";
            comando.CommandType = CommandType.Text;

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.CerrarConexion();
            return tabla;
        }
    }
}
