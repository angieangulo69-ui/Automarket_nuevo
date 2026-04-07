using Acceso_Datos;

namespace Logica
{
    public class Logica_Cliente
    {
        private Datos_Cliente datos = new Datos_Cliente();
        public bool Agregar(string nombre, string identificacion, bool activo, DateTime fechaRegistro, DateTime fechaNacimiento)
        {
            // Validar registros maximos
            if (datos.ObtenerCantidad() >= 5)
                return false;

            // Validar identificación única
            if (datos.ExisteIdentificacion(nuevo.Identificacion))
                return false;
            // Crear nuevo cliente
            datos.Insertar(nuevo);
            return true;
        }

    }
}
    

