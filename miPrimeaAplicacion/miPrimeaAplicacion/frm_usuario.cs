using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace miPrimeaAplicacion {
    public partial class frm_usuario : Form {
        Conexion objConexion = new Conexion();
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        String accion = "nuevo";
        int posicion = 0;

        public frm_usuario() {
            InitializeComponent();
        }

        private void frm_usuario_Load(object sender, EventArgs e)
        {
            obtenerDatos();
        }
        private void obtenerDatos()
        {
            ds = objConexion.obtenerDatos();
            dt = ds.Tables["usuarios_USTR081726"];
            dt.PrimaryKey = new DataColumn[] { dt.Columns["idUsuario"] };
            if (posicion > dt.Rows.Count - 1) posicion = dt.Rows.Count - 1;
            if (posicion < 0) posicion = 0;
            mostrarDatos();
        }
        private void mostrarDatos()
        {
            if (dt.Rows.Count > 0){
                lblIdUsuario.Text = dt.Rows[posicion]["idUsuario"].ToString();
                txtUsuario.Text = dt.Rows[posicion]["usuario"].ToString();
                txtClave.Text = dt.Rows[posicion]["clave"].ToString();
                txtConfirmarClave.Text = dt.Rows[posicion]["clave"].ToString();
                txtNombre.Text = dt.Rows[posicion]["nombre"].ToString();
                txtDireccion.Text = dt.Rows[posicion]["direccion"].ToString();
                txtTelefono.Text = dt.Rows[posicion]["telefono"].ToString();

                lblRegistros.Text = (posicion + 1) + " de " + dt.Rows.Count;
            }else{
                limpiarControles();
                lblRegistros.Text = "0 de 0";
            }
        }
        private void limpiarControles()
        {
            lblIdUsuario.Text = "";
            txtUsuario.Text = "";
            txtClave.Text = "";
            txtConfirmarClave.Text = "";
            txtNombre.Text = "";
            txtDireccion.Text = "";
            txtTelefono.Text = "";
        }
        private void activarDesactivarCtrls(Boolean estado)
        {
            grbDatos.Enabled = estado;
            grbNavegacion.Enabled = !estado;
            btnEliminar.Enabled = !estado;
        }

        // ------------- Edicion -------------
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (btnAgregar.Text == "Agregar"){
                btnAgregar.Text = "Guardar";
                btnModificar.Text = "Cancelar";
                accion = "nuevo";
                limpiarControles();
                activarDesactivarCtrls(true);
                txtUsuario.Focus();
            }else{//Guardar
                guardar();
            }
        }
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (btnModificar.Text == "Modificar"){
                if (dt.Rows.Count == 0) return;
                btnAgregar.Text = "Guardar";
                btnModificar.Text = "Cancelar";
                accion = "modificar";
                activarDesactivarCtrls(true);
                txtUsuario.Focus();
            }else{//Cancelar
                mostrarDatos();
                activarDesactivarCtrls(false);
                btnAgregar.Text = "Agregar";
                btnModificar.Text = "Modificar";
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dt.Rows.Count == 0) return;
            if (MessageBox.Show("Esta seguro de eliminar a " + txtUsuario.Text,
                "Eliminando usuarios", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                String respuesta = objConexion.mantenimiento_usuarios_USTR081726(
                    new String[] { lblIdUsuario.Text, "", "", "", "", "" }, "eliminar"
                );
                if (respuesta != "1"){
                    MessageBox.Show(respuesta, "Error al eliminar usuarios.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }else{
                    posicion = 0;
                    obtenerDatos();
                }
            }
        }
        private void guardar()
        {
            if (!validar()) return; //Si no cumple las validaciones, no guarda

            String[] usuarios = {
                lblIdUsuario.Text, txtUsuario.Text.Trim(), txtClave.Text,
                txtNombre.Text.Trim(), txtDireccion.Text.Trim(), txtTelefono.Text.Trim()
            };
            String respuesta = objConexion.mantenimiento_usuarios_USTR081726(usuarios, accion);
            if (respuesta != "1"){
                MessageBox.Show(respuesta, "Error al guardar usuarios.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }else{
                activarDesactivarCtrls(false);
                btnAgregar.Text = "Agregar";
                btnModificar.Text = "Modificar";
                if (accion == "nuevo") posicion = int.MaxValue; //ir al ultimo registro (el nuevo)
                obtenerDatos();
            }
        }

        // ------------- Validaciones -------------
        private Boolean validar()
        {
            String usuario = txtUsuario.Text.Trim();
            String clave = txtClave.Text;

            //Usuario: minimo 6 y maximo 16 caracteres
            if (usuario.Length < 6 || usuario.Length > 16){
                MessageBox.Show("El usuario debe tener como minimo 6 y como maximo 16 caracteres.",
                    "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return false;
            }
            //Clave: confirmacion
            if (clave != txtConfirmarClave.Text){
                MessageBox.Show("La clave y su confirmacion no son iguales.",
                    "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmarClave.Focus();
                return false;
            }
            //Clave: debe llevar letras y numeros
            if (!clave.Any(char.IsLetter) || !clave.Any(char.IsDigit)){
                MessageBox.Show("La clave debe contener letras y numeros.",
                    "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClave.Focus();
                return false;
            }
            if (txtNombre.Text.Trim() == ""){
                MessageBox.Show("Ingrese el nombre del usuario.",
                    "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }
            //Usuario repetido
            String filtro = "usuario = '" + usuario.Replace("'", "''") + "'";
            if (accion == "modificar") filtro += " AND idUsuario <> " + lblIdUsuario.Text;
            if (dt.Select(filtro).Length > 0){
                MessageBox.Show("Ese usuario ya existe, elija otro.",
                    "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return false;
            }
            return true;
        }

        // ------------- Navegacion -------------
        private void btnPrimero_Click(object sender, EventArgs e)
        {
            posicion = 0;
            mostrarDatos();
        }
        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (posicion > 0){
                posicion--;
                mostrarDatos();
            }else{
                MessageBox.Show("Estas en el primer registro.", "Navegacion de Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (posicion < dt.Rows.Count - 1){
                posicion++;
                mostrarDatos();
            }else{
                MessageBox.Show("Estas en el ultimo registro.", "Navegacion de Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnUltimo_Click(object sender, EventArgs e)
        {
            posicion = dt.Rows.Count - 1;
            mostrarDatos();
        }
    }
}
