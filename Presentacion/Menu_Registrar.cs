using System;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class Menu_Registrar : Form
    {
        public Menu_Registrar()
        {
            InitializeComponent(); 
            this.StartPosition = FormStartPosition.CenterScreen; // Centrar la ventana al abrir
        }

        private void Menu_Registrar_Load(object sender, EventArgs e)
        {

        }

        private void btn_atras_Click(object sender, EventArgs e)
        {
            //Llamo a la ventana principal del menu
            MenuPrincipal Menu = new MenuPrincipal();
            Menu.Show();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            //Salir de la aplicacion
            Application.Exit();
        }

        private void btn_catevehiculo_Click(object sender, EventArgs e)
        {
            //Llamo a la ventana de  Registrar de categoria de vehiculos
            RegistroCategoVehiculos RegistroCategoVehiculos = new RegistroCategoVehiculos();
            RegistroCategoVehiculos.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_vehiculo_Click(object sender, EventArgs e)
        {
            //Llamo a la ventana de Registrar de vehiculos
            RegistroVehiculo Registro_Vehiculos = new RegistroVehiculo();
            Registro_Vehiculos.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_vendedor_Click(object sender, EventArgs e)
        {
            // Llamo a la ventana de  Registrar de vehiculos
            RegistrarVendedor Registro_Vendedores = new RegistrarVendedor();
            Registro_Vendedores.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_sucursal_Click(object sender, EventArgs e)
        {
            // Llamo a la ventana de  Registrarde sucursales
            RegistrarSucursal Registrar_Sucursales = new RegistrarSucursal();
            Registrar_Sucursales.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_cliente_Click(object sender, EventArgs e)
        {
            // Llamo a la ventana de Registrar de sucursales
            RegistroCliente Registrar_Clientes = new RegistroCliente();
            Registrar_Clientes.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_vehiculosucursal_Click(object sender, EventArgs e)
        {
            // Llamo a la ventana de  Registrar de sucursales
            Asociar_VehiculoSucursal Registrar_Vehiculo_Sucursal = new Asociar_VehiculoSucursal();
            Registrar_Vehiculo_Sucursal.Show();
            this.Close(); //Cierra la ventana actual
        }
    }
}
