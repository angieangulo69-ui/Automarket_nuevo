using System;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // Centrar la ventana al abrir
        }

        private void btn_registrar_Click(object sender, EventArgs e)
        {
            //Llamo a la ventana de registro
            Menu_Registrar registrosForm = new Menu_Registrar();
            registrosForm.Show(); 
        }

        private void btn_consultar_Click(object sender, EventArgs e)
        {
            //Llamo a la ventana de consultas
            Menu_Consultar Consultas = new Menu_Consultar();
            Consultas.Show();
        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            //Salir de la aplicacion
            Application.Exit();
        }
    }
}
