using System;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class Menu_Consultar : Form
    {
        public Menu_Consultar()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // Centrar la ventana al abrir
        }

        private void Menu_Consultar_Load(object sender, EventArgs e)
        {

        }

        private void btn_catevehiculo_Click(object sender, EventArgs e)
        {
            //Llamo a la ventana de consulta de categoria de vehiculos
            ConsultaCateVehiculo Consulta_CAtegoriaVehiculos = new ConsultaCateVehiculo();
            Consulta_CAtegoriaVehiculos.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_vehiculo_Click(object sender, EventArgs e)
        {
            //Llamo a la ventana de consulta de vehiculos
            ConsultaVehiculos Consulta_Vehiculos = new ConsultaVehiculos();
            Consulta_Vehiculos.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_vendedor_Click(object sender, EventArgs e)
        {
            // Llamo a la ventana de consulta de vehiculos
            ConsultaVendedores Consulta_Vendedores = new ConsultaVendedores();
            Consulta_Vendedores.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_atras_Click(object sender, EventArgs e)
        {
            //Llamo a la ventana principal del menu
            MenuPrincipal Menu = new MenuPrincipal();
            Menu.Show();
        }

        private void btn_sucursal_Click(object sender, EventArgs e)
        {
            // Llamo a la ventana de consulta de sucursales
            sucursalesRegistradas Consulta_Sucursales = new sucursalesRegistradas();
            Consulta_Sucursales.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_cliente_Click(object sender, EventArgs e)
        {
            // Llamo a la ventana de consulta de sucursales
            ConsultaClientes Consulta_Clientes = new ConsultaClientes();
            Consulta_Clientes.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_vehiculosucursal_Click(object sender, EventArgs e)
        {
            // Llamo a la ventana de consulta de sucursales
            Asociar_VehiculoSucursal Consulta_Vehiculo_Sucursal = new Asociar_VehiculoSucursal();
            Consulta_Vehiculo_Sucursal.Show();
            this.Close(); //Cierra la ventana actual
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            //Salir de la aplicacion
            Application.Exit();
        }
    }
}
