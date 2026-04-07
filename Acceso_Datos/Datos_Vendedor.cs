using Entidades;
using System.Data;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    public class Datos_Vendedor
    {

        private Conexion conexion = new Conexion();
  
        public void Insertar(Vendedor vendedor)
        {
            SqlCommand comando = new SqlCommand();

            comando.Connection = conexion.AbrirConexion();

            comando.CommandText = "INSERT INTO Vendedor (NombreCompleto,identificacion,FechaIngreso, FechaNacimiento, Telefono) VALUES (@NombreCompleto,@Identificacion,@FechaIngreso,@FechaNacimiento, @Telefono)";
            comando.CommandType = CommandType.Text;
            comando.Parameters.AddWithValue("@NombreCompleto", vendedor.NombreCompleto);
            comando.Parameters.AddWithValue("@Identificacion", vendedor.Identificacion);
            comando.Parameters.AddWithValue("@FechaIngreso", vendedor.FechaIngreso);
            comando.Parameters.AddWithValue("@FechaNacimiento", vendedor.FechaNacimiento);
            comando.Parameters.AddWithValue("@Telefono", vendedor.Telefono);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();

            conexion.CerrarConexion();
        }
        public int ObtenerCantidad()
        {
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Vendedor", conexion.AbrirConexion());
            int cantidad = (int)cmd.ExecuteScalar();
            conexion.CerrarConexion();
            return cantidad;
        }
        public bool ExisteIdentificacion(string identificacion)
        {
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Vendedor WHERE Identificacion = @id", conexion.AbrirConexion());
            cmd.Parameters.AddWithValue("@id", identificacion);

            int existe = (int)cmd.ExecuteScalar();

            conexion.CerrarConexion();
            return existe > 0;
        }

        public DataTable Mostrar()
        {
            DataTable tabla = new DataTable();
            SqlCommand comando = new SqlCommand();

            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "SELECT * FROM Vendedor";
            comando.CommandType = CommandType.Text;

            SqlDataReader leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.CerrarConexion();
            return tabla;
        }
    }

}


