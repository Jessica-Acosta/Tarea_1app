namespace Tarea_1app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        public bool ValidarCedulaEcuatoriana(string cedula)
        {
            if (cedula.Length != 10 || !cedula.All(char.IsDigit))
                return false;

            int provincia = int.Parse(cedula.Substring(0, 2));
            int tercerDigito = int.Parse(cedula.Substring(2, 1));

            if (provincia < 1 || provincia > 24 || tercerDigito >= 6)
                return false;

            int[] coeficientes = { 2, 1, 2, 1, 2, 1, 2, 1, 2 };
            int suma = 0;

            for (int i = 0; i < 9; i++)
            {
                int valor = int.Parse(cedula[i].ToString()) * coeficientes[i];
                suma += valor > 9 ? valor - 9 : valor;
            }

            int digitoVerificador = int.Parse(cedula[9].ToString());
            int resultado = suma % 10 == 0 ? 0 : 10 - (suma % 10);

            return resultado == digitoVerificador;
        }
        private void txtCedula_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtCedula_Leave(object sender, EventArgs e)
        {
            string cedula = txtCedula.Text;
            if (!string.IsNullOrEmpty(cedula))
            {
                if (ValidarCedulaEcuatoriana(cedula))
                {
                    MessageBox.Show("Cédula válida.");
                }
                else
                {
                    MessageBox.Show("Cédula inválida.");
                }

            }
        }
        private bool ValidarDatosClientes()
        {
            string cedula = txtCedula.Text.Trim();
            if (cedula.Length != 10 || !ValidarCedulaEcuatoriana(cedula))
            {
                MessageBox.Show("Ingrese una cédula válida de 10 dígitos.");
                txtCedula.Focus();
                return false;
            }

            if (txtNombre.Text.Trim().Length == 0)
            {
                MessageBox.Show("Ingrese el nombre del cliente.");
                txtNombre.Focus();
                return false;
            }

            if (!int.TryParse(txtEdad.Text.Trim(), out int edad) || edad < 0 || edad > 120)
            {
                MessageBox.Show("Ingrese una edad válida.");
                txtEdad.Focus();
                return false;
            }

            string email = txtEmail.Text.Trim();
            if (email.Length == 0 || !email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Ingrese un correo electrónico válido.");
                txtEmail.Focus();
                return false;
            }

            if (cmbRegion.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una región.");
                cmbRegion.Focus();
                return false;
            }

            if (txtDireccion.Text.Trim().Length == 0)
            {
                MessageBox.Show("Ingrese la dirección del cliente.");
                txtDireccion.Focus();
                return false;
            }

            return true; 
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (ValidarDatosClientes())
            {
                MessageBox.Show($"Cliente {txtNombre.Text} registrado exitosamente.");
            }
        }


    }
}
