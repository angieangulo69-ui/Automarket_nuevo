using System.Data;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    public class Datos_Vehiculo
    {

        private Conexion conexion = new Conexion();
        SqlCommand comando = new SqlCommand();
        SqlDataReader leer;
        DataTable tabla = new DataTable();

        public void Insertar(string marca, string modelo, int anio, decimal precio ,int idcategoria, string estado)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "INSERT INTO VehiculoSucursal (Marca, Modelo, Anio, precio,IdCategoria) VALUES (@Marca, @Modelo, @Anio, @precio, @IdCategoria, @Estado)";
            comando.CommandType = CommandType.Text;
            comando.Parameters.AddWithValue("@Marca", marca);
            comando.Parameters.AddWithValue("@Modelo", modelo);         
            comando.Parameters.AddWithValue("@Anio", anio);
            comando.Parameters.AddWithValue("@Precio", precio);
            comando.Parameters.AddWithValue("@IdCategoria", idcategoria);
            comando.Parameters.AddWithValue("@Estado", estado);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
        }
        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "SELECT * FROM Vehiculo";
            comando.CommandType = CommandType.Text;

            leer = comando.ExecuteReader();
            tabla.Load(leer);

            conexion.CerrarConexion();
            return tabla;
        }
    }
}
