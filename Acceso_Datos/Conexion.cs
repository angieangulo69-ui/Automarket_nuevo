using System.Data;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    public class Conexion
    {
        public  SqlConnection conexion = new SqlConnection("Data Source=Angie\\angie;Initial Catalog=AutoMarket;Integrated Security=True");

        public SqlCommand comando;
        public SqlDataAdapter da;
        public DataSet ds = new DataSet();
        public  SqlCommandBuilder builer;
        public bool Conectar()
        {
            try
            {
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                return true;

            }
            catch (Exception ex)
            {
               return false;
            }
            finally
            {
                conexion.Close();
            }
        }

        public SqlConnection AbrirConexion()
        {
            if (conexion.State == ConnectionState.Closed)
                conexion.Open();

            return conexion;
        }

        public SqlConnection CerrarConexion()
        {
            if (conexion.State == ConnectionState.Open)
                conexion.Close();

            return conexion;
        }
    }
}
    


