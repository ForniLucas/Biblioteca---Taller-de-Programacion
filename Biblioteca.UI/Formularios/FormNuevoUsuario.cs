using System;
using System.Windows.Forms;
using Biblioteca.Dominio;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Ventana para registrar un usuario: un lector (usuario simple) o un administrador, que además tiene
    /// usuario y contraseña para iniciar sesión.
    /// </summary>
    /// <remarks>
    /// Se abre encima de <see cref="FormUsuarios"/> con <c>ShowDialog</c>. Devuelve <c>DialogResult.OK</c> si se
    /// registró el usuario, que queda en <see cref="Registrado"/>. Los errores se muestran dentro de la ventana,
    /// como en el inicio de sesión. "Cancelar" y Esc la cierran sin registrar nada.
    /// También se abre al arrancar la aplicación, con <see cref="ParaPrimerAdministrador"/>, cuando todavía no hay
    /// ningún administrador.
    /// </remarks>
    public partial class FormNuevoUsuario : Form
    {
        private readonly ServicioUsuario servicioUsuario;

        /// <summary>
        /// Crea la ventana con los campos vacíos, para un lector.
        /// </summary>
        /// <param name="servicioUsuario">Servicio de usuarios.</param>
        public FormNuevoUsuario(ServicioUsuario servicioUsuario)
        {
            InitializeComponent();
            this.servicioUsuario = servicioUsuario;
            Tema.PrepararBotones(this);
            MostrarCuenta();
            ActiveControl = txtNombre;
        }

        /// <summary>El usuario registrado, o null si se canceló.</summary>
        public Usuario Registrado { get; private set; }

        /// <summary>
        /// Crea la ventana para registrar el primer administrador, cuando todavía no hay ninguno: sin la opción de
        /// lector, con un aviso arriba, y "Salir" en lugar de "Cancelar", porque sin administrador no se puede entrar.
        /// </summary>
        /// <param name="servicioUsuario">Servicio de usuarios.</param>
        /// <returns>La ventana lista para mostrar con <c>ShowDialog</c>.</returns>
        public static FormNuevoUsuario ParaPrimerAdministrador(ServicioUsuario servicioUsuario)
        {
            FormNuevoUsuario ventana = new FormNuevoUsuario(servicioUsuario);
            ventana.rbAdministrador.Checked = true;
            ventana.rbLector.Visible = false;
            ventana.rbAdministrador.Visible = false;
            ventana.lblAviso.Visible = true;
            ventana.lblTitulo.Text = "Primer administrador";
            ventana.Text = "Primer administrador";
            ventana.btnCancelar.Text = "Salir";
            // Se abre antes que cualquier otra ventana: se centra en la pantalla y aparece en la barra de tareas.
            ventana.StartPosition = FormStartPosition.CenterScreen;
            ventana.ShowInTaskbar = true;
            ventana.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            return ventana;
        }

        private void Tipo_CheckedChanged(object sender, EventArgs e)
        {
            MostrarCuenta();
        }

        /// <summary>
        /// Muestra el usuario y la contraseña solo para un administrador: los lectores no inician sesión.
        /// </summary>
        private void MostrarCuenta()
        {
            pnlCuenta.Visible = rbAdministrador.Checked;
            lblError.Visible = false;
        }

        /// <summary>
        /// Registra el usuario con <see cref="ServicioUsuario.Alta"/>. Si falta un dato, o si el servicio lo
        /// rechaza porque el DNI o el nombre de usuario ya existen, lo dice en la ventana y no la cierra.
        /// </summary>
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            bool esAdministrador = rbAdministrador.Checked;
            TextBox vacio = PrimerCampoVacio();
            if (vacio != null)
            {
                MostrarError("Completá nombre, apellido, DNI y email" + (esAdministrador ? ", usuario y contraseña." : "."));
                vacio.Focus();
                return;
            }

            Usuario usuario;
            if (esAdministrador)
            {
                usuario = new Administrador(txtNombre.Text.Trim(), txtApellido.Text.Trim(), txtDni.Text.Trim(),
                    txtEmail.Text.Trim(), txtTelefono.Text.Trim(), txtNombreUsuario.Text.Trim(), txtContrasenia.Text);
            }
            else
            {
                usuario = new Simple(txtNombre.Text.Trim(), txtApellido.Text.Trim(), txtDni.Text.Trim(),
                    txtEmail.Text.Trim(), txtTelefono.Text.Trim());
            }

            try
            {
                servicioUsuario.Alta(usuario);
            }
            catch (UsuarioException ex)
            {
                MostrarError(ex.Message);
                return;
            }
            Registrado = usuario;
            DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// Busca el primer dato obligatorio que está vacío. El teléfono no es obligatorio.
        /// </summary>
        /// <returns>El campo vacío, o null si están todos completos.</returns>
        private TextBox PrimerCampoVacio()
        {
            foreach (TextBox campo in new[] { txtNombre, txtApellido, txtDni, txtEmail })
            {
                if (campo.Text.Trim() == "")
                {
                    return campo;
                }
            }
            if (rbAdministrador.Checked)
            {
                if (txtNombreUsuario.Text.Trim() == "")
                {
                    return txtNombreUsuario;
                }
                if (txtContrasenia.Text == "")
                {
                    return txtContrasenia;
                }
            }
            return null;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }
    }
}
