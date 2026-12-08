using System;
using System.Data;
using System.Windows.Forms;

namespace miPrimeaAplicacion {
    public partial class login : Form {
        Conexion objConexion = new Conexion();
        int intentos = 0;

        public login() {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() == "" || txtClave.Text == "")
            {
                MessageBox.Show("Ingrese el usuario y la clave.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataSet ds = objConexion.obtenerDatos();
            DataTable dt = ds.Tables["usuarios_USTR081726"];

            String usuario = txtUsuario.Text.Trim().Replace("'", "''");
            String clave = txtClave.Text.Replace("'", "''");
            DataRow[] encontrado = dt.Select("usuario = '" + usuario + "' AND clave = '" + clave + "'");

            if (encontrado.Length > 0)
            {
                DialogResult = DialogResult.OK; //Acceso permitido
                Close();
            }
            else
            {
                intentos++;
                MessageBox.Show("Usuario o clave incorrectos. Acceso denegado.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClave.Clear();
                txtUsuario.Focus();
                if (intentos >= 3)
                {
                    MessageBox.Show("Demasiados intentos fallidos. La aplicacion se cerrara.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
