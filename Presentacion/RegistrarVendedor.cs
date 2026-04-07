using System;
using System.Windows.Forms;


namespace Presentacion
{
    public partial class RegistrarVendedor : Form
    {
        public RegistrarVendedor()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // Centrar la ventana al abrir
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ConfigurarDataGridView();
            CargarGrid();
        }

        private void btn_Registrar_Click(object sender, EventArgs e)
        {
            try
            {    // Validar campos vacíos y formato de teléfono e ID
                if (string.IsNullOrWhiteSpace(txt_nombre.Text) || !mtxt_id.MaskCompleted || !mtxt_telefono.MaskCompleted)
                {
                    MessageBox.Show("Debe completar todos los campos correctamente.");
                    return;
                }

                string identificacion = mtxt_id.Text;
                string nombre = txt_nombre.Text;
                string telefono = mtxt_telefono.Text;
                DateTime fechaNacimiento = dateTime_nacimiento.Value;
                DateTime fechaIngreso = dateTime_ingreso.Value;


                // Validar mayoría de edad
                int edad = DateTime.Now.Year - fechaNacimiento.Year;
                if (fechaNacimiento > DateTime.Now.AddYears(-edad))
                    edad--;

                if (edad < 18)
                {
                    MessageBox.Show("El vendedor debe ser mayor de edad.");
                    return;
                }
                // Validar fecha de ingreso no mayor al día actual
                if (fechaIngreso.Date > DateTime.Now.Date)
                {
                    MessageBox.Show("La fecha de ingreso no puede ser mayor al día actual.");
                    return;
                }
                //Crear un nuevo objeto Vendedor con los datos ingresados
                Vendedor nuevo = new Vendedor(identificacion, nombre, fechaNacimiento, fechaIngreso, telefono);
                
                // Validar ID único
                Logica_Vendedor logica = new Logica_Vendedor();

                if (!logica.Agregar(nuevo))
                {
                    MessageBox.Show("No se pudo registrar el vendedor. Puede estar lleno el cupo o la identificación ya existe.");
                    return;
                }

                CargarGrid();
                LimpiarCampos();

                MessageBox.Show("Vendedor registrado correctamente."); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //----------- MÉTODOS -----------
        private void ConfigurarDataGridView()
        {
            // Configura el DataGridView para mostrar los vendedores registrados
            dataGridView_RegistrosVendedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Ajusta el tamaño de las filas automáticamente
            dataGridView_RegistrosVendedores.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            // Evita que el usuario edite las celdas
            dataGridView_RegistrosVendedores.ReadOnly = true;
            // Evita que el usuario seleccione filas completas
            dataGridView_RegistrosVendedores.AllowUserToAddRows = false;
        }

        private void CargarGrid()
        { // Carga los vendedores registrados en el DataGridView
            Logica_Vendedor logica = new Logica_Vendedor();

            dataGridView_RegistrosVendedores.DataSource = logica.Mostrar();
        }

        private void LimpiarCampos()
        { // Limpia los campos del formulario y restablece las fechas al valor predeterminado

            mtxt_id.Clear();
            txt_nombre.Clear();
            mtxt_telefono.Clear();
            dateTime_nacimiento.Value = DateTime.Now;
            dateTime_ingreso.Value = DateTime.Now;
            txt_nombre.Focus(); // Coloca el cursor en el campo nombre para facilitar el ingreso del siguiente vendedor
        }

        private void RegistrarVendedor_Load(object sender, EventArgs e)
        {
            CargarGrid();
        }
    }
}
