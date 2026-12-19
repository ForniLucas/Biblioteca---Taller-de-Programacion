using System;
using System.Windows.Forms;
using Biblioteca.Dominio;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Pantalla de inicio de sesión. Solo los usuarios administradores pueden operar el sistema.
    /// </summary>
    public partial class FormLogin : Form
    {
        private readonly ServicioUsuario servicioUsuario;

        /// <summary>Nombre del usuario que inició sesión correctamente.</summary>
        public string UsuarioIngresado { get; private set; }

        /// <summary>
        /// Crea la pantalla de inicio de sesión.
        /// </summary>
        /// <param name="servicioUsuario">Servicio que comprueba usuario y contraseña.</param>
        public FormLogin(ServicioUsuario servicioUsuario)
        {
            InitializeComponent();
            this.servicioUsuario = servicioUsuario;
            picBuho.Image = Imagenes.Cargar(Imagenes.Login);
            // El mismo búho que el ejecutable (ApplicationIcon del .csproj), en la barra de título y la de tareas.
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (usuario.Length == 0 || contrasena.Length == 0)
            {
                MostrarError("Completá usuario y contraseña.");
                return;
            }

            try
            {
                servicioUsuario.IniciarSesion(usuario, contrasena);
            }
            catch (UsuarioException ex)
            {
                MostrarError(ex.Message);
                txtContrasena.Clear();
                txtContrasena.Focus();
                return;
            }

            UsuarioIngresado = usuario;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }
    }
}
