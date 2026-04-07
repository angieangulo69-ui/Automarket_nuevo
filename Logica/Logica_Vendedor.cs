using Acceso_Datos;
using Entidades;
using System.Data; // Agregado para usar DataTable

namespace Logica
{
    public class Logica_Vendedor
    {
        private Datos_Vendedor datos = new Datos_Vendedor(); 
        public bool Agregar(Vendedor nuevo )
        {
            // Validar que no se exceda el límite de vendedores 
            if (datos.ObtenerCantidad() >= 20)
                return false;
            // Validar que la identificación no se repita
            if (datos.ExisteIdentificacion(nuevo.Identificacion))
                return false;

            // Agregar el nuevo vendedor a la base de dsatos
            datos.Insertar (nuevo);

            return true;
        }

        public DataTable Mostrar()
        {
            return datos.Mostrar();
        }

    }
}

